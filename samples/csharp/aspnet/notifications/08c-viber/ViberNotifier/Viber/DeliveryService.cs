using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ViberNotifier.Models;

namespace ViberNotifier.Viber;

// Та сама черга, що й для SMS; реалізацію відправника вибирає поле Channel
public class DeliveryService(
    IServiceScopeFactory scopeFactory,
    IOptions<ViberOptions> options,
    ILogger<DeliveryService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await DeliverDueAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Обробка черги Viber не вдалася");
            }
        }
    }

    private async Task DeliverDueAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var now = DateTime.UtcNow;
        var due = await db.Messages
            .Where(m => m.Status == MessageStatus.Pending && m.NextAttemptAt <= now)
            .OrderBy(m => m.Id)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var message in due)
        {
            message.Attempts++;
            try
            {
                var sender = scope.ServiceProvider.GetRequiredKeyedService<IViberSender>(message.Channel);
                message.ProviderMessageId = await sender.SendAsync(message, cancellationToken);
                message.Status = MessageStatus.Sent;
                message.LastError = null;
                logger.LogInformation("Повідомлення {Id} прийнято ({Channel}), спроба {Attempt}",
                    message.Id, message.Channel, message.Attempts);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                RegisterFailure(message, ex);
            }

            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private void RegisterFailure(ViberMessage message, Exception exception)
    {
        message.LastError = exception.Message;

        var rejected = exception as ViberSendException;
        var delays = options.Value.RetryDelaysSeconds;

        if (rejected is { IsPermanent: true } || message.Attempts > delays.Length)
        {
            message.Status = MessageStatus.Failed;
            logger.LogError("Повідомлення {Id} не буде відправлено: {Error}", message.Id, exception.Message);
            return;
        }

        if (rejected is not null)
            message.RequestId = Guid.NewGuid().ToString("N");

        var delay = delays[message.Attempts - 1];
        message.NextAttemptAt = DateTime.UtcNow.AddSeconds(delay);
        logger.LogWarning("Повідомлення {Id}: спроба {Attempt} не вдалася, наступна через {Delay} с. {Error}",
            message.Id, message.Attempts, delay, exception.Message);
    }
}
