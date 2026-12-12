// Клас залежить від інтерфейсу, тому реалізацію можна замінити, не змінюючи його
OrderService shop = new OrderService(new ConsoleNotifier());
shop.Place("піца");

MemoryNotifier memory = new MemoryNotifier();
OrderService silent = new OrderService(memory);
silent.Place("чай");
silent.Place("кава");
Console.WriteLine($"у пам'яті: {string.Join(" | ", memory.Messages)}");

interface INotifier
{
    void Send(string message);
}

class ConsoleNotifier : INotifier
{
    public void Send(string message) => Console.WriteLine($"на екран: {message}");
}

class MemoryNotifier : INotifier
{
    public List<string> Messages { get; } = [];

    public void Send(string message) => Messages.Add(message);
}

class OrderService
{
    private readonly INotifier _notifier;

    public OrderService(INotifier notifier) => _notifier = notifier;

    public void Place(string dish) => _notifier.Send($"замовлено: {dish}");
}
