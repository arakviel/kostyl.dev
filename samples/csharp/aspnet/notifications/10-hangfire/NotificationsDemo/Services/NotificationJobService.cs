using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Models;

namespace NotificationsDemo.Services;

public class NotificationJobService(
    AppDbContext db,
    NotificationBroadcaster broadcaster,
    ILogger<NotificationJobService> logger) : INotificationJobService
{
    private static int _retryAttempts;

    public async Task SendUrgentNotificationAsync(int userId, string message)
    {
        await SaveAndBroadcastAsync(userId, "urgent", message);
        logger.LogInformation("Термінову нотифікацію надіслано користувачу {UserId}", userId);
    }

    public async Task SendDelayedReminderAsync(int userId, string message)
    {
        await SaveAndBroadcastAsync(userId, "reminder", message);
        logger.LogInformation("Відкладене нагадування надіслано користувачу {UserId}", userId);
    }

    public async Task PrepareReportAsync(int userId, string reportCode)
    {
        await Task.Delay(300); // Імітація формування звіту
        logger.LogInformation("Звіт {ReportCode} для користувача {UserId} сформовано", reportCode, userId);
    }

    public async Task SendReportReadyAsync(int userId, string reportCode)
    {
        await SaveAndBroadcastAsync(userId, "report", $"Звіт {reportCode} готовий до завантаження");
        logger.LogInformation("Повідомлення про готовність звіту {ReportCode} надіслано", reportCode);
    }

    public Task SendWithRetryDemoAsync(string target)
    {
        var attempt = Interlocked.Increment(ref _retryAttempts);
        logger.LogInformation("Спроба #{Attempt} відправки до {Target}", attempt, target);

        if (attempt % 3 != 0)
            throw new InvalidOperationException("Тимчасова недоступність зовнішнього шлюзу");

        logger.LogInformation("Успішна відправка до {Target} на спробі #{Attempt}", target, attempt);
        return Task.CompletedTask;
    }

    public async Task CleanupOldNotificationsAsync(CancellationToken cancellationToken)
    {
        var cutoff = DateTime.UtcNow.AddDays(-30);
        var deleted = await db.Notifications
            .Where(n => n.IsRead && n.CreatedAt < cutoff)
            .ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation("Очищення прочитаних нотифікацій: видалено {Count}", deleted);
    }

    private async Task SaveAndBroadcastAsync(int userId, string type, string message)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            Message = message,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        db.Notifications.Add(notification);
        await db.SaveChangesAsync();

        broadcaster.Broadcast(userId, new NotificationResponse(
            notification.Id,
            notification.Type,
            notification.Message,
            notification.ActionUrl,
            notification.IsRead,
            notification.CreatedAt));
    }
}
