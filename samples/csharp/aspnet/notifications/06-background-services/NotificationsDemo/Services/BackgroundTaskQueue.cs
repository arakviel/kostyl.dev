using System.Threading.Channels;

namespace NotificationsDemo.Services;

public interface IBackgroundTaskQueue
{
    int Count { get; }

    ValueTask EnqueueAsync(Func<IServiceProvider, CancellationToken, Task> task,
        CancellationToken cancellationToken = default);

    IAsyncEnumerable<Func<IServiceProvider, CancellationToken, Task>> ReadAllAsync(
        CancellationToken cancellationToken);
}

public class BackgroundTaskQueue : IBackgroundTaskQueue
{
    private readonly Channel<Func<IServiceProvider, CancellationToken, Task>> _channel;

    public BackgroundTaskQueue(int capacity = 100)
    {
        _channel = Channel.CreateBounded<Func<IServiceProvider, CancellationToken, Task>>(
            new BoundedChannelOptions(capacity)
            {
                // Черга повна: той, хто додає, асинхронно чекає на місце
                FullMode = BoundedChannelFullMode.Wait
            });
    }

    public int Count => _channel.Reader.Count;

    public ValueTask EnqueueAsync(Func<IServiceProvider, CancellationToken, Task> task,
        CancellationToken cancellationToken = default) =>
        _channel.Writer.WriteAsync(task, cancellationToken);

    public IAsyncEnumerable<Func<IServiceProvider, CancellationToken, Task>> ReadAllAsync(
        CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}
