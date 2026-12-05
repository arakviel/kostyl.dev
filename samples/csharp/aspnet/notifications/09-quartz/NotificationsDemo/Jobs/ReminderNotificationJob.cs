using NotificationsDemo.Models;
using NotificationsDemo.Services;
using Quartz;

namespace NotificationsDemo.Jobs;

public record ReminderInput(int UserId, string Message, string? ActionUrl);

public class ReminderNotificationJob(
    AppDbContext db,
    NotificationBroadcaster broadcaster,
    ILogger<ReminderNotificationJob> logger) : IJob<ReminderInput>
{
    public async ValueTask Execute(
        IJobExecutionContext context,
        ReminderInput input,
        CancellationToken cancellationToken)
    {
        var notification = new Notification
        {
            UserId = input.UserId,
            Type = "reminder",
            Message = input.Message,
            ActionUrl = input.ActionUrl,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        db.Notifications.Add(notification);
        await db.SaveChangesAsync(cancellationToken);

        broadcaster.Broadcast(input.UserId, new NotificationResponse(
            notification.Id,
            notification.Type,
            notification.Message,
            notification.ActionUrl,
            notification.IsRead,
            notification.CreatedAt));

        logger.LogInformation(
            "Відкладене нагадування #{NotificationId} надіслано користувачу {UserId} (тригер {TriggerKey})",
            notification.Id, input.UserId, context.Trigger.Key);
    }
}
