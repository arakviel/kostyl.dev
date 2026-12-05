using TelegramNotifier.Models;

namespace TelegramNotifier.Notifications;

public enum NotificationChannelType { Telegram, Email, WebPush, Sms }

public enum NotificationPriority { Low, Normal, High, Critical }

public enum DispatchStrategy { PriorityFirst, AllAvailable, UserPreference }

public class NotificationMessage
{
    public string Subject { get; init; } = string.Empty;
    public string TextBody { get; init; } = string.Empty;
    public string? HtmlBody { get; init; }
    public string? TelegramHtml { get; init; }
    public NotificationPriority Priority { get; init; } = NotificationPriority.Normal;
}

public interface INotificationChannel
{
    NotificationChannelType ChannelType { get; }
    bool CanSendTo(AppUser user);
    Task<bool> SendAsync(AppUser user, NotificationMessage message, CancellationToken cancellationToken);
}
