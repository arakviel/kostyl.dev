using System.Text.Json;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using TelegramNotifier.Data;
using TelegramNotifier.Models;

namespace TelegramNotifier.Services;

public class CampaignOrchestrator(
    AppDbContext db,
    IBackgroundJobClient jobs,
    ILogger<CampaignOrchestrator> logger)
{
    private const int BatchSize = 10; // у production типово 500–1000

    [Queue("campaigns")]
    [AutomaticRetry(Attempts = 1)]
    public async Task StartCampaignAsync(int campaignId)
    {
        var campaign = await db.NotificationCampaigns.FindAsync(campaignId)
            ?? throw new InvalidOperationException($"Кампанію {campaignId} не знайдено");

        campaign.Status = CampaignStatus.Starting;
        campaign.StartedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var chatIds = await db.Users
            .Where(u => u.TelegramChatId != null && u.IsTelegramEnabled)
            .OrderBy(u => u.Id)
            .Select(u => u.TelegramChatId!.Value)
            .ToArrayAsync();

        campaign.TotalRecipients = chatIds.Length;
        campaign.Status = chatIds.Length == 0 ? CampaignStatus.Completed : CampaignStatus.InProgress;
        await db.SaveChangesAsync();

        var batchNumber = 0;
        foreach (var chunk in chatIds.Chunk(BatchSize))
        {
            batchNumber++;
            var batch = new CampaignBatch
            {
                CampaignId = campaignId,
                BatchNumber = batchNumber,
                RecipientCount = chunk.Length,
                ChatIdsJson = JsonSerializer.Serialize(chunk)
            };
            db.CampaignBatches.Add(batch);
            await db.SaveChangesAsync();

            // Передаємо лише int batch.Id, а не масив із 1000 chatId
            batch.HangfireJobId = jobs.Enqueue<ITelegramNotificationService>(
                "campaigns",
                x => x.SendBatchAsync(batch.Id, CancellationToken.None));
            await db.SaveChangesAsync();
        }

        logger.LogInformation("Кампанію {CampaignId} розбито на {Batches} батчів ({Total} отримувачів)",
            campaignId, batchNumber, chatIds.Length);
    }
}
