// Рівень 2. Історія повідомлень, яка не росте без меж
History history = new(capacity: 50);

for (int i = 1; i <= 10_000; i++)
{
    history.Add($"повідомлення {i} " + new string('.', 1_000));
}

long used = GC.GetTotalMemory(forceFullCollection: true);

Console.WriteLine($"зберігається: {history.Count}");
Console.WriteLine($"перше з них: {history.First()[..18].TrimEnd(' ', '.')}");
Console.WriteLine($"зайнято менше 5 МБ: {used < 5_000_000}");

class History(int capacity)
{
    private readonly Queue<string> _messages = new(capacity);

    public int Count => _messages.Count;

    public string First() => _messages.Peek();

    public void Add(string message)
    {
        if (_messages.Count == capacity)
        {
            _messages.Dequeue();
        }

        _messages.Enqueue(message);
    }
}
