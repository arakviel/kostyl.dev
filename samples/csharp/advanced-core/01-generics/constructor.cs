// new() дозволяє створювати об'єкти типу T
Counter[] counters = CreateMany<Counter>(3);
counters[1].Value = 5;

foreach (Counter counter in counters)
{
    Console.Write($"{counter.Value} ");
}

Console.WriteLine();
Console.WriteLine(CreateMany<List<string>>(2).Length);
Console.WriteLine(CreateMany<int>(2)[0]); // у значущого типу конструктор без параметрів є завжди

static T[] CreateMany<T>(int count) where T : new()
{
    T[] items = new T[count];

    for (int i = 0; i < count; i++)
    {
        items[i] = new T();
    }

    return items;
}

class Counter
{
    public int Value { get; set; }
}
