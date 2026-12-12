// Подія настає один раз, коли лічильник доходить до межі
Counter counter = new Counter(3);
counter.LimitReached += Report.Full;

for (int i = 1; i <= 5; i++)
{
    counter.Increase();
    Console.WriteLine($"значення: {counter.Value}");
}

class Counter
{
    private readonly int _limit;

    public Counter(int limit) => _limit = limit;

    public int Value { get; private set; }

    public event EventHandler? LimitReached;

    public void Increase()
    {
        Value++;

        if (Value == _limit)
        {
            LimitReached?.Invoke(this, EventArgs.Empty);
        }
    }
}

static class Report
{
    public static void Full(object? sender, EventArgs e) => Console.WriteLine("межу досягнуто");
}
