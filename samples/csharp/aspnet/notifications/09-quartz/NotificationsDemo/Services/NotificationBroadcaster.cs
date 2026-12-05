using System.Threading.Channels;
using NotificationsDemo.Models;

namespace NotificationsDemo.Services;

// Singleton-сервіс: зберігає активні SSE-канали для кожного userId
public class NotificationBroadcaster
{
    private readonly Dictionary<int, List<Channel<NotificationResponse>>> _userChannels = new();
    private readonly Lock _lock = new();

    public Channel<NotificationResponse> Subscribe(int userId)
    {
        var channel = Channel.CreateBounded<NotificationResponse>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });

        lock (_lock)
        {
            if (!_userChannels.TryGetValue(userId, out var channels))
            {
                channels = [];
                _userChannels[userId] = channels;
            }

            channels.Add(channel);
        }

        return channel;
    }

    public void Unsubscribe(int userId, Channel<NotificationResponse> channel)
    {
        lock (_lock)
        {
            if (_userChannels.TryGetValue(userId, out var channels))
            {
                channels.Remove(channel);
                if (channels.Count == 0)
                    _userChannels.Remove(userId);
            }
        }

        channel.Writer.TryComplete();
    }

    public void Broadcast(int userId, NotificationResponse notification)
    {
        List<Channel<NotificationResponse>> snapshot;

        lock (_lock)
        {
            if (!_userChannels.TryGetValue(userId, out var channels))
                return;

            snapshot = [.. channels];
        }

        foreach (var channel in snapshot)
        {
            channel.Writer.TryWrite(notification);
        }
    }
}
