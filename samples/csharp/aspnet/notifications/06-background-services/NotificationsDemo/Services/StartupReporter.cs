using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Models;

namespace NotificationsDemo.Services;

// Одна дія під час старту й одна під час зупинки: циклу немає, тому досить IHostedService
public class StartupReporter(IServiceScopeFactory scopeFactory, ILogger<StartupReporter> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var unread = await db.Notifications.CountAsync(n => !n.IsRead, cancellationToken);
        logger.LogInformation("Непрочитаних нотифікацій на старті: {Count}", unread);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Застосунок зупиняється");
        return Task.CompletedTask;
    }
}
