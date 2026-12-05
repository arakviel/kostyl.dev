using System.Text.Json;
using System.Threading.RateLimiting;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types.Enums;
using TelegramNotifier.Data;
using TelegramNotifier.Models;

namespace TelegramNotifier.Services;

public interface ITelegramNotificationService
{
    [Queue("default")]
    [AutomaticRetry(Attempts = 5, DelaysInSeconds = [5, 15, 30, 60, 120])]
    Task SendMessageAsync(long chatId, string text, bool useHtml = false);

    [Queue("campaigns")]
    [AutomaticRetry(Attempts = 3, DelaysInSeconds = [10, 30, 60])]
    Task SendBatchAsync(int batchId, CancellationToken cancellationToken);
}

public class TelegramNotificationService(
    ITelegramBotClient bot,
    AppDbContext db,
    IConfiguration config,
    ILogger<TelegramNotificationService> logger) : ITelegramNotificationService
{
    public async Task SendMessageAsync(long chatId, string text, bool useHtml = false)
    {
        try
        {
            await bot.SendMessage(
                chatId: chatId,
                text: text,
                parseMode: useHtml ? ParseMode.Html : ParseMode.None);

            logger.LogInformation("Telegram-повідомлення надіслано до chatId {ChatId}", chatId);
        }
        catch (ApiRequestException ex) when (ex.ErrorCode == 403)
        {
            // Користувач заблокував бота — позначаємо неактивним і не перекидаємо виняток
            await DisableUserTelegramAsync(chatId, CancellationToken.None);
            logger.LogWarning("Користувач {ChatId} заблокував бота (403); канал вимкнено", chatId);
        }
        catch (ApiRequestException ex) when (ex.ErrorCode == 429)
        {
            var retryAfter = ex.Parameters?.RetryAfter ?? 30;
            logger.LogWarning("Перевищено ліміт Telegram (429), пауза {Seconds} с", retryAfter);
            await Task.Delay(TimeSpan.FromSeconds(retryAfter + 1));
            throw; // Hangfire поставить задачу на повтор
        }
    }

    public async Task SendBatchAsync(int batchId, CancellationToken cancellationToken)
    {
        var batch = await db.CampaignBatches
            .Include(b => b.Campaign)
            .FirstOrDefaultAsync(b => b.Id == batchId, cancellationToken)
            ?? throw new InvalidOperationException($"Батч {batchId} не знайдено");

        var chatIds = JsonSerializer.Deserialize<long[]>(batch.ChatIdsJson) ?? [];
        var maxPerSecond = config.GetValue("Telegram:MaxMessagesPerSecond", 25);

        using var rateLimiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = maxPerSecond,
            TokensPerPeriod = maxPerSecond,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = int.MaxValue,
            AutoReplenishment = true
        });
        using var concurrency = new SemaphoreSlim(maxPerSecond, maxPerSecond);

        var successCount = 0;
        var blockedCount = 0;
        var failedCount = 0;
        var blockedChatIds = new System.Collections.Concurrent.ConcurrentBag<long>();

        var tasks = chatIds.Select(async chatId =>
        {
            using var lease = await rateLimiter.AcquireAsync(1, cancellationToken);
            if (!lease.IsAcquired)
            {
                Interlocked.Increment(ref failedCount);
                return;
            }

            await concurrency.WaitAsync(cancellationToken);
            try
            {
                await bot.SendMessage(chatId: chatId, text: batch.Campaign.MessageText);
                Interlocked.Increment(ref successCount);
            }
            catch (ApiRequestException ex) when (ex.ErrorCode == 403)
            {
                Interlocked.Increment(ref blockedCount);
                blockedChatIds.Add(chatId);
            }
            catch (ApiRequestException ex) when (ex.ErrorCode == 429)
            {
                var retryAfter = ex.Parameters?.RetryAfter ?? 30;
                logger.LogWarning("Батч {BatchId}: отримано 429, очікуємо {Seconds} с", batchId, retryAfter);
                await Task.Delay(TimeSpan.FromSeconds(retryAfter + 1), cancellationToken);
                Interlocked.Increment(ref failedCount);
                throw;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Interlocked.Increment(ref failedCount);
                logger.LogError(ex, "Помилка відправки до {ChatId}", chatId);
            }
            finally
            {
                concurrency.Release();
            }
        });

        await Task.WhenAll(tasks);

        if (!blockedChatIds.IsEmpty)
        {
            var blocked = blockedChatIds.ToArray();
            await db.Users
                .Where(u => u.TelegramChatId != null && blocked.Contains(u.TelegramChatId.Value))
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsTelegramEnabled, false), cancellationToken);
        }

        batch.SentCount = successCount;
        batch.BlockedCount = blockedCount;
        batch.FailedCount = failedCount;
        batch.CompletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        // Оновлюємо зведені лічильники кампанії безпосередньо в БД
        var stats = await db.CampaignBatches
            .Where(b => b.CampaignId == batch.CampaignId)
            .GroupBy(b => b.CampaignId)
            .Select(g => new
            {
                Sent = g.Sum(x => x.SentCount),
                Blocked = g.Sum(x => x.BlockedCount),
                Failed = g.Sum(x => x.FailedCount),
                Pending = g.Count(x => x.CompletedAt == null)
            })
            .FirstAsync(cancellationToken);

        batch.Campaign.SentCount = stats.Sent;
        batch.Campaign.BlockedCount = stats.Blocked;
        batch.Campaign.FailedCount = stats.Failed;
        if (stats.Pending == 0)
        {
            batch.Campaign.Status = CampaignStatus.Completed;
            batch.Campaign.CompletedAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Батч #{BatchNumber} кампанії {CampaignId}: надіслано {Sent}, заблоковано {Blocked}, помилок {Failed}",
            batch.BatchNumber, batch.CampaignId, successCount, blockedCount, failedCount);
    }

    private async Task DisableUserTelegramAsync(long chatId, CancellationToken cancellationToken)
    {
        await db.Users
            .Where(u => u.TelegramChatId == chatId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsTelegramEnabled, false), cancellationToken);
    }
}
