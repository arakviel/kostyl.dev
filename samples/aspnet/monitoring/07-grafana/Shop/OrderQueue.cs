using System.Threading.Channels;

namespace Shop;

// Черга в пам'яті: API приймає замовлення одразу, а обробляє їх фоновий сервіс.
public sealed class OrderQueue
{
    private readonly Channel<Order> _channel = Channel.CreateUnbounded<Order>();

    public int Length => _channel.Reader.Count;

    public void Add(Order order) => _channel.Writer.TryWrite(order);

    public IAsyncEnumerable<Order> ReadAllAsync(CancellationToken token) => _channel.Reader.ReadAllAsync(token);
}
