using NotificationsDemo.Models;
using NotificationsDemo.Services;

namespace NotificationsDemo.Endpoints;

public static class BulkEndpoints
{
    public static void MapBulkEndpoints(this WebApplication app)
    {
        app.MapPost("/notifications/bulk-async", ScheduleBulk);
    }

    private static async Task<IResult> ScheduleBulk(
        BulkCreateNotificationRequest request,
        IBackgroundTaskQueue queue,
        CancellationToken requestAborted)
    {
        var userIds = request.UserIds.Distinct().ToArray();
        if (userIds.Length is 0 or > 1000)
            return Results.BadRequest(new { message = "Від 1 до 1000 одержувачів." });

        // Одна задача на одного одержувача
        foreach (var userId in userIds)
        {
            await queue.EnqueueAsync(async (services, cancellationToken) =>
            {
                var db = services.GetRequiredService<AppDbContext>();
                var broadcaster = services.GetRequiredService<NotificationBroadcaster>();
                var logger = services.GetRequiredService<ILogger<BackgroundTaskQueue>>();

                await Task.Delay(500, cancellationToken); // імітація повільної відправки

                var notification = new Notification
                {
                    UserId = userId, Type = request.Type,
                    Message = request.Message, ActionUrl = request.ActionUrl
                };
                db.Notifications.Add(notification);
                await db.SaveChangesAsync(cancellationToken);

                broadcaster.Broadcast(userId, new NotificationResponse(
                    notification.Id, notification.Type, notification.Message,
                    notification.ActionUrl, false, notification.CreatedAt));

                logger.LogInformation("Оброблено одержувача {UserId}", userId);
            }, requestAborted);
        }

        return Results.Accepted(value: new { queued = userIds.Length });
    }
}
