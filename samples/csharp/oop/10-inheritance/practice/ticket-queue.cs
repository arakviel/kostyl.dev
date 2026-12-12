// Практичне завдання 4: черга талонів через композицію
TicketQueue queue = new TicketQueue();
queue.Add("Олена");
queue.Add("Тарас");
queue.Add("Ірина");

Console.WriteLine($"у черзі: {queue.Count}");
Console.WriteLine($"наступний: {queue.Next()}");
Console.WriteLine($"наступний: {queue.Next()}");
Console.WriteLine($"у черзі: {queue.Count}");

sealed class TicketQueue
{
    private readonly List<string> _names = [];

    public int Count => _names.Count;

    public void Add(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _names.Add(name);
    }

    public string Next()
    {
        if (_names.Count == 0)
        {
            throw new InvalidOperationException("черга порожня");
        }
        string name = _names[0];
        _names.RemoveAt(0);
        return name;
    }
}
