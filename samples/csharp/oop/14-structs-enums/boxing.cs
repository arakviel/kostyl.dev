// Змінна типу інтерфейсу тримає упаковану копію структури
Counter counter = new Counter();
IIncrementable boxed = counter;

boxed.Increase();
boxed.Increase();

Console.WriteLine($"структура: {counter.Value}");
Console.WriteLine($"копія в купі: {((Counter)boxed).Value}");

interface IIncrementable
{
    void Increase();
}

struct Counter : IIncrementable
{
    public int Value { get; private set; }

    public void Increase() => Value++;
}
