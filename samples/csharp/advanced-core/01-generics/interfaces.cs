// Узагальнений інтерфейс і дві його реалізації
IStorage<string> last = new LastIn<string>();
IStorage<string> first = new FirstIn<string>();

Fill(last);
Fill(first);

Console.WriteLine($"останнім прийшов:  {last.Take()}");
Console.WriteLine($"першим прийшов:    {first.Take()}");

static void Fill(IStorage<string> storage)
{
    storage.Put("лист");
    storage.Put("посилка");
}

interface IStorage<T>
{
    int Count { get; }

    void Put(T item);

    T Take();
}

class LastIn<T> : IStorage<T>
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public void Put(T item) => _items.Add(item);

    public T Take()
    {
        T item = _items[^1];
        _items.RemoveAt(_items.Count - 1);
        return item;
    }
}

class FirstIn<T> : IStorage<T>
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public void Put(T item) => _items.Add(item);

    public T Take()
    {
        T item = _items[0];
        _items.RemoveAt(0);
        return item;
    }
}
