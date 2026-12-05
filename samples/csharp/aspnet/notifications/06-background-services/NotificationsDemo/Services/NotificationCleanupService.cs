using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Models;

namespace NotificationsDemo.Services;

// Періодично видаляє старі прочитані нотифікації
public class NotificationCleanupService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<NotificationCleanupService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var period = TimeSpan.FromSeconds(configuration.GetValue("Cleanup:PeriodSeconds", 3600));
        var maxAge = TimeSpan.FromDays(configuration.GetValue("Cleanup:MaxAgeDays", 30.0));
        using var timer = new PeriodicTimer(period);

        do
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var border = DateTime.UtcNow - maxAge;
                var deleted = await db.Notifications
                    .Where(n => n.IsRead && n.CreatedAt < border)
                    .ExecuteDeleteAsync(stoppingToken);

                logger.LogInformation("Очищення: видалено {Count}", deleted);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Очищення не вдалося");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
