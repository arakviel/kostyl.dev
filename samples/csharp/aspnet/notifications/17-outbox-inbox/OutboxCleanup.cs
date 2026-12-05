using Microsoft.EntityFrameworkCore;

namespace OutboxDemo;

// Таблиці outbox та inbox ростуть без кінця, якщо їх не чистити
public sealed class OutboxCleanup(IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        do
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var border = DateTime.UtcNow.AddDays(-7);

            await db.Outbox.Where(m => m.ProcessedAt < border).ExecuteDeleteAsync(stoppingToken);
            await db.Inbox.Where(m => m.ProcessedAt < border).ExecuteDeleteAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
