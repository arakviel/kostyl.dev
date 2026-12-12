// Індексатор списку й readonly-поле віддають копію структури
List<Counter> list = [new Counter()];
list[0].Increase();
Console.WriteLine($"список: {list[0].Value}");

Meter meter = new Meter();
meter.Tick();
Console.WriteLine($"readonly-поле: {meter.Count}");

Counter[] array = [new Counter()];
array[0].Increase();
Console.WriteLine($"масив: {array[0].Value}");

Counter copy = list[0];
copy.Increase();
list[0] = copy;
Console.WriteLine($"замінили елемент: {list[0].Value}");

struct Counter
{
    public int Value { get; private set; }

    public void Increase() => Value++;
}

class Meter
{
    private readonly Counter _counter;

    public int Count => _counter.Value;

    public void Tick() => _counter.Increase();
}
