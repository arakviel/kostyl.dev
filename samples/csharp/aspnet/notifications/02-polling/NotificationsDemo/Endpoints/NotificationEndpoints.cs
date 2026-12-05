using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Models;

namespace NotificationsDemo.Endpoints;

public static class NotificationEndpoints
{
    public static void MapNotificationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/notifications");

        group.MapGet("/", GetAllNotifications);
        group.MapGet("/unread-count", GetUnreadCount);
        group.MapGet("/poll", LongPollForNotifications);
        group.MapGet("/{id:int}", GetNotificationById);
        group.MapPost("/", CreateNotification);
        group.MapPost("/bulk", CreateBulkNotifications);
        group.MapPatch("/{id:int}/read", MarkAsRead);
        group.MapPatch("/read-all", MarkAllAsRead);
        group.MapDelete("/{id:int}", DeleteNotification);
    }

    // GET /notifications?userId=1&onlyUnread=true&page=1&pageSize=20
    private static async Task<IResult> GetAllNotifications(
        AppDbContext db,
        int userId,
        bool onlyUnread = false,
        int page = 1,
        int pageSize = 20)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId);

        if (onlyUnread)
            query = query.Where(n => !n.IsRead);

        var notifications = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new NotificationResponse(
                n.Id, n.Type, n.Message, n.ActionUrl, n.IsRead, n.CreatedAt))
            .ToListAsync();

        return Results.Ok(notifications);
    }

    // GET /notifications/unread-count?userId=1
    private static async Task<IResult> GetUnreadCount(AppDbContext db, int userId)
    {
        var count = await db.Notifications
            .AsNoTracking()
            .CountAsync(n => n.UserId == userId && !n.IsRead);

        return Results.Ok(new UnreadCountResponse(count));
    }

    // GET /notifications/5
    private static async Task<IResult> GetNotificationById(AppDbContext db, int id)
    {
        var notification = await db.Notifications
            .AsNoTracking()
            .Where(n => n.Id == id)
            .Select(n => new NotificationResponse(
                n.Id, n.Type, n.Message, n.ActionUrl, n.IsRead, n.CreatedAt))
            .FirstOrDefaultAsync();

        if (notification is null)
            return Results.NotFound(new { message = $"Нотифікацію з Id={id} не знайдено." });

        return Results.Ok(notification);
    }

    // POST /notifications
    private static async Task<IResult> CreateNotification(
        AppDbContext db,
        CreateNotificationRequest request)
    {
        var notification = new Notification
        {
            UserId = request.UserId,
            Type = request.Type,
            Message = request.Message,
            ActionUrl = request.ActionUrl,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        db.Notifications.Add(notification);
        await db.SaveChangesAsync();

        return Results.Created($"/notifications/{notification.Id}",
            new NotificationResponse(
                notification.Id, notification.Type, notification.Message,
                notification.ActionUrl, notification.IsRead, notification.CreatedAt));
    }

    // POST /notifications/bulk
    private static async Task<IResult> CreateBulkNotifications(
        AppDbContext db,
        BulkCreateNotificationRequest request)
    {
        if (request.UserIds.Length == 0)
            return Results.BadRequest(new { message = "Список UserIds не може бути порожнім." });

        if (request.UserIds.Length > 1000)
            return Results.BadRequest(new { message = "Максимум 1000 одержувачів за один запит." });

        var now = DateTime.UtcNow;
        var notifications = request.UserIds
            .Distinct()
            .Select(userId => new Notification
            {
                UserId = userId,
                Type = request.Type,
                Message = request.Message,
                ActionUrl = request.ActionUrl,
                IsRead = false,
                CreatedAt = now
            })
            .ToList();

        // Краще так: AddRange + SaveChangesAsync виконує пакетну вставку замість N окремих запитів
        db.Notifications.AddRange(notifications);
        await db.SaveChangesAsync();

        var createdIds = notifications.Select(n => n.Id).ToArray();

        return Results.Created("/notifications/bulk",
            new BulkCreateResult(notifications.Count, createdIds));
    }

    // PATCH /notifications/5/read
    private static async Task<IResult> MarkAsRead(AppDbContext db, int id)
    {
        var notification = await db.Notifications.FindAsync(id);

        if (notification is null)
            return Results.NotFound(new { message = $"Нотифікацію з Id={id} не знайдено." });

        if (notification.IsRead)
            return Results.Ok(new { message = "Нотифікація вже позначена як прочитана." });

        notification.IsRead = true;
        await db.SaveChangesAsync();

        return Results.Ok(new { message = "Нотифікацію позначено як прочитану." });
    }

    // PATCH /notifications/read-all?userId=1
    private static async Task<IResult> MarkAllAsRead(AppDbContext db, int userId)
    {
        var updated = await db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

        return Results.Ok(new { message = $"Позначено {updated} нотифікацій як прочитані." });
    }

    // DELETE /notifications/5
    private static async Task<IResult> DeleteNotification(AppDbContext db, int id)
    {
        var notification = await db.Notifications.FindAsync(id);

        if (notification is null)
            return Results.NotFound(new { message = $"Нотифікацію з Id={id} не знайдено." });

        db.Notifications.Remove(notification);
        await db.SaveChangesAsync();

        return Results.NoContent();
    }

    // GET /notifications/poll?userId=1&lastCheckedAt=2026-12-04T10:00:00Z
    private static async Task<IResult> LongPollForNotifications(
        AppDbContext db,
        int userId,
        DateTime? lastCheckedAt,
        CancellationToken cancellationToken)
    {
        var timeout = TimeSpan.FromSeconds(30);
        // Якщо клієнт передав ISO-рядок із суфіксом Z, ASP.NET прив'язує DateTime як Local:
        // переводимо в UTC, щоб порівняння з CreatedAt (UTC) у SQLite було коректним.
        var checkFrom = lastCheckedAt.HasValue
            ? (lastCheckedAt.Value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(lastCheckedAt.Value, DateTimeKind.Utc)
                : lastCheckedAt.Value.ToUniversalTime())
            : DateTime.UtcNow.AddMinutes(-1);

        var deadline = DateTime.UtcNow.Add(timeout);

        while (DateTime.UtcNow < deadline)
        {
            if (cancellationToken.IsCancellationRequested)
                return Results.NoContent();

            var newNotifications = await db.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId && n.CreatedAt > checkFrom)
                .OrderBy(n => n.CreatedAt)
                .Select(n => new NotificationResponse(
                    n.Id, n.Type, n.Message, n.ActionUrl, n.IsRead, n.CreatedAt))
                .ToListAsync(cancellationToken);

            if (newNotifications.Count > 0)
                return Results.Ok(newNotifications);

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return Results.NoContent();
            }
        }

        return Results.Ok(Array.Empty<NotificationResponse>());
    }
}
