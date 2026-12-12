// Обгортка з тим самим інтерфейсом додає підрахунок, не змінюючи сховище
CountingStore store = new CountingStore(new MemoryStore());
Fill(store);

Console.WriteLine($"theme:    {store.Find("theme") ?? "немає"}");
Console.WriteLine($"language: {store.Find("language") ?? "немає"}");
Console.WriteLine($"font:     {store.Find("font") ?? "немає"}");
Console.WriteLine($"читань: {store.Reads}, не знайдено: {store.Misses}");

void Fill(IStore target)
{
    target.Save("theme", "dark");
    target.Save("language", "uk");
    target.Save("theme", "light");
}

interface IStore
{
    void Save(string key, string value);

    string? Find(string key);
}

class MemoryStore : IStore
{
    private readonly Dictionary<string, string> _items = [];

    public void Save(string key, string value) => _items[key] = value;

    public string? Find(string key) => _items.GetValueOrDefault(key);
}

class CountingStore : IStore
{
    private readonly IStore _inner;

    public CountingStore(IStore inner) => _inner = inner;

    public int Reads { get; private set; }

    public int Misses { get; private set; }

    public void Save(string key, string value) => _inner.Save(key, value);

    public string? Find(string key)
    {
        Reads++;
        string? value = _inner.Find(key);

        if (value is null)
        {
            Misses++;
        }

        return value;
    }
}
