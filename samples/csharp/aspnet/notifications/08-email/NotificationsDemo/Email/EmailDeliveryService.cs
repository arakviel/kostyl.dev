using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NotificationsDemo.Models;

namespace NotificationsDemo.Email;

// Бере з таблиці листи, час яких настав, і відправляє їх
public class EmailDeliveryService(
    IServiceScopeFactory scopeFactory,
    IOptions<EmailOptions> options,
    ILogger<EmailDeliveryService> logger) : BackgroundService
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
                logger.LogError(ex, "Обробка черги листів не вдалася");
            }
        }
    }

    private async Task DeliverDueAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var now = DateTime.UtcNow;
        var due = await db.Emails
            .Where(e => e.Status == EmailStatus.Pending && e.NextAttemptAt <= now)
            .OrderBy(e => e.Id)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var email in due)
        {
            email.Attempts++;
            try
            {
                await sender.SendAsync(new EmailMessage(email.To, email.ToName, email.Subject,
                    email.Html, email.Text, email.MessageId), cancellationToken);

                email.Status = EmailStatus.Sent;
                email.SentAt = DateTime.UtcNow;
                email.LastError = null;
                logger.LogInformation("Лист {Id} відправлено, спроба {Attempt}", email.Id, email.Attempts);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                RegisterFailure(email, ex);
            }

            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private void RegisterFailure(OutgoingEmail email, Exception exception)
    {
        email.LastError = exception.Message;

        // 5xx — сервер відмовив остаточно; 4xx і мережеві збої — тимчасові
        var permanent = exception is SmtpCommandException smtp && (int)smtp.StatusCode >= 500;
        var delays = options.Value.RetryDelaysSeconds;

        if (permanent || email.Attempts > delays.Length)
        {
            email.Status = EmailStatus.Failed;
            logger.LogError("Лист {Id} не буде відправлено, спроб: {Attempts}. {Error}",
                email.Id, email.Attempts, exception.Message);
            return;
        }

        var delay = delays[email.Attempts - 1];
        email.NextAttemptAt = DateTime.UtcNow.AddSeconds(delay);
        logger.LogWarning("Лист {Id}: спроба {Attempt} не вдалася, наступна через {Delay} с. {Error}",
            email.Id, email.Attempts, delay, exception.Message);
    }
}
