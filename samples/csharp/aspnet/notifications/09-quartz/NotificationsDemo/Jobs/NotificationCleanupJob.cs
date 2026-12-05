using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Models;
using Quartz;

namespace NotificationsDemo.Jobs;

// Якщо попередній запуск ще триває, новий не стартує паралельно
[DisallowConcurrentExecution]
public class NotificationCleanupJob(
    AppDbContext db,
    ILogger<NotificationCleanupJob> logger) : IJob
{
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        var cutoff = DateTime.UtcNow.AddDays(-30);
        var deleted = await db.Notifications
            .Where(n => n.IsRead && n.CreatedAt < cutoff)
            .ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation(
            "Очищення прочитаних нотифікацій (старших за {Cutoff:u}): видалено {Count}",
            cutoff, deleted);
    }
}
