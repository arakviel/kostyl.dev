// Практичне завдання 3: кільцевий буфер останніх значень
LastValues values = new LastValues(3);
values.Add(10);
values.Add(20);
Console.WriteLine($"кількість {values.Count}: {values[0]}, {values[^1]}");

values.Add(30);
values.Add(40);
values.Add(50);
Console.WriteLine($"кількість {values.Count}: {values[0]}, {values[1]}, {values[2]}");
Console.WriteLine($"найновіше: {values[^1]}");

class LastValues
{
    private readonly int[] _items;
    private int _added;

    public LastValues(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        _items = new int[capacity];
    }

    public int Count => Math.Min(_added, _items.Length);

    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "немає такого елемента");
            }
            int oldest = _added - Count;
            return _items[(oldest + index) % _items.Length];
        }
    }

    public void Add(int value)
    {
        _items[_added % _items.Length] = value;
        _added++;
    }
}
