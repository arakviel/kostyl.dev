using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Models;

namespace NotificationsDemo.Services;

// Забирає з бази нотифікації без PushedAt і відправляє їх
public class PushDeliveryService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<PushDeliveryService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var period = TimeSpan.FromSeconds(configuration.GetValue("Push:PeriodSeconds", 5));
        using var timer = new PeriodicTimer(period);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await DeliverPendingAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Відправка push не вдалася");
            }
        }
    }

    private async Task DeliverPendingAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sender = scope.ServiceProvider.GetRequiredService<WebPushSender>();

        var pending = await db.Notifications
            .Where(n => n.PushedAt == null && !n.IsRead)
            .OrderBy(n => n.Id)
            .Take(50)
            .ToListAsync(cancellationToken);

        foreach (var notification in pending)
        {
            await sender.SendAsync(notification, cancellationToken);
            notification.PushedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
