using TelegramNotifier.Data;
using TelegramNotifier.Models;

namespace TelegramNotifier.Notifications;

public record DispatchResult(int UserId, Dictionary<string, bool> Channels);

public class ChannelDispatcher(
    IEnumerable<INotificationChannel> channels,
    AppDbContext db,
    ILogger<ChannelDispatcher> logger)
{
    public async Task<DispatchResult> DispatchAsync(
        int userId,
        NotificationMessage message,
        DispatchStrategy strategy = DispatchStrategy.UserPreference,
        CancellationToken cancellationToken = default)
    {
        var user = await db.Users.FindAsync([userId], cancellationToken)
            ?? throw new InvalidOperationException($"Користувача {userId} не знайдено");

        var selectedChannels = strategy switch
        {
            DispatchStrategy.AllAvailable or DispatchStrategy.UserPreference =>
                channels.Where(c => c.CanSendTo(user)).ToList(),
            DispatchStrategy.PriorityFirst =>
                SelectByPriority(user, message.Priority),
            _ => throw new ArgumentOutOfRangeException(nameof(strategy))
        };

        if (selectedChannels.Count == 0)
        {
            logger.LogWarning("Немає доступних каналів для користувача {UserId} ({Strategy})", userId, strategy);
            return new DispatchResult(userId, []);
        }

        var results = await Task.WhenAll(selectedChannels.Select(async channel =>
        {
            var ok = await channel.SendAsync(user, message, cancellationToken);
            return (channel.ChannelType.ToString(), ok);
        }));

        logger.LogInformation("Диспетчер відправив до {UserId} через: {Channels}",
            userId, string.Join(", ", results.Select(r => $"{r.Item1}={r.ok}")));

        return new DispatchResult(userId, results.ToDictionary(r => r.Item1, r => r.ok));
    }

    private List<INotificationChannel> SelectByPriority(AppUser user, NotificationPriority priority)
    {
        NotificationChannelType[] order = priority switch
        {
            NotificationPriority.Critical => [NotificationChannelType.Sms, NotificationChannelType.Telegram, NotificationChannelType.Email],
            NotificationPriority.High => [NotificationChannelType.Telegram, NotificationChannelType.Email],
            NotificationPriority.Normal => [NotificationChannelType.Telegram, NotificationChannelType.WebPush, NotificationChannelType.Email],
            NotificationPriority.Low => [NotificationChannelType.Email],
            _ => []
        };

        if (priority is NotificationPriority.Critical or NotificationPriority.High)
            return channels.Where(c => order.Contains(c.ChannelType) && c.CanSendTo(user)).ToList();

        foreach (var preferred in order)
        {
            var match = channels.FirstOrDefault(c => c.ChannelType == preferred && c.CanSendTo(user));
            if (match is not null)
                return [match];
        }

        return [];
    }
}
