// Для структури делегат зберігає запаковану копію
Counter counter = new Counter();
Step step = counter.Increase;

step();
step();

Console.WriteLine($"змінна: {counter.Value}");
Console.WriteLine($"копія в делегаті: {((Counter)step.Target!).Value}");

delegate void Step();

struct Counter
{
    public int Value { get; private set; }

    public void Increase() => Value++;
}
