// Параметр типу інтерфейсу пакує структуру, обмеження — ні
Counter counter = new Counter();

IncreaseThroughInterface(counter);
Console.WriteLine($"через IIncrementable: {counter.Value}");

IncreaseThroughConstraint(ref counter);
Console.WriteLine($"через обмеження:      {counter.Value}");

static void IncreaseThroughInterface(IIncrementable target) => target.Increase();

static void IncreaseThroughConstraint<T>(ref T target) where T : IIncrementable =>
    target.Increase();

interface IIncrementable
{
    void Increase();
}

struct Counter : IIncrementable
{
    public int Value { get; private set; }

    public void Increase() => Value++;
}
