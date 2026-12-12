using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmsNotifier.Models;

namespace SmsNotifier.Sms;

// Бере з таблиці повідомлення, час яких настав, і передає провайдеру
public class SmsDeliveryService(
    IServiceScopeFactory scopeFactory,
    IOptions<SmsOptions> options,
    ILogger<SmsDeliveryService> logger) : BackgroundService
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
                logger.LogError(ex, "Обробка черги SMS не вдалася");
            }
        }
    }

    private async Task DeliverDueAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var now = DateTime.UtcNow;
        var due = await db.Messages
            .Where(s => s.Status == SmsStatus.Pending && s.NextAttemptAt <= now)
            .OrderBy(s => s.Id)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var sms in due)
        {
            sms.Attempts++;
            try
            {
                // Реалізацію вибираємо за ключем: turbosms, alphasms або twilio
                var sender = scope.ServiceProvider.GetRequiredKeyedService<ISmsSender>(sms.Provider);
                sms.ProviderMessageId = await sender.SendAsync(sms, cancellationToken);

                sms.Status = SmsStatus.Sent;
                sms.SentAt = DateTime.UtcNow;
                sms.LastError = null;
                logger.LogInformation("SMS {Id} прийнято провайдером {Provider}, спроба {Attempt}",
                    sms.Id, sms.Provider, sms.Attempts);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                RegisterFailure(sms, ex);
            }

            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private void RegisterFailure(OutgoingSms sms, Exception exception)
    {
        sms.LastError = exception.Message;

        var rejected = exception as SmsSendException;
        var delays = options.Value.RetryDelaysSeconds;

        if (rejected is { IsPermanent: true } || sms.Attempts > delays.Length)
        {
            sms.Status = SmsStatus.Failed;
            logger.LogError("SMS {Id} не буде відправлено, спроб: {Attempts}. {Error}",
                sms.Id, sms.Attempts, exception.Message);
            return;
        }

        // Провайдер відповів відмовою — повідомлення не створено, наступна спроба є новим запитом.
        // Обрив або таймаут — результат невідомий, тому RequestId лишається тим самим
        if (rejected is not null)
            sms.RequestId = Guid.NewGuid().ToString("N");

        var delay = delays[sms.Attempts - 1];
        sms.NextAttemptAt = DateTime.UtcNow.AddSeconds(delay);
        logger.LogWarning("SMS {Id}: спроба {Attempt} не вдалася, наступна через {Delay} с. {Error}",
            sms.Id, sms.Attempts, delay, exception.Message);
    }
}
