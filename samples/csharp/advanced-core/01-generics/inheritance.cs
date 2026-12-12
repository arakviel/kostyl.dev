// Наслідування: аргумент типу задають або передають далі
IntJournal points = new IntJournal();
points.Add(10);
points.Add(15);
Console.WriteLine($"сума: {points.Sum()}, записів: {points.Count}");

Journal<string> events = new LoudJournal<string>();
events.Add("вхід");
events.Add("вихід");
Console.WriteLine($"записів: {events.Count}");

class Journal<T>
{
    protected List<T> Items { get; } = [];

    public int Count => Items.Count;

    public virtual void Add(T item) => Items.Add(item);
}

class IntJournal : Journal<int>
{
    public int Sum()
    {
        int sum = 0;

        foreach (int item in Items)
        {
            sum += item;
        }

        return sum;
    }
}

class LoudJournal<T> : Journal<T>
{
    public override void Add(T item)
    {
        Console.WriteLine($"+ {item}");
        base.Add(item);
    }
}
