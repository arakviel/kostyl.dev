// Порядок: спершу вид типу або базовий клас, далі інтерфейси, new() останнім
Registry<string, Card> cards = new Registry<string, Card>();
cards.Create("A-1");
cards.Create("A-2");
Console.WriteLine($"карток: {cards.Count}");

class Registry<TKey, TValue>
    where TKey : notnull, IComparable<TKey>
    where TValue : class, IIdentified<TKey>, new()
{
    private readonly Dictionary<TKey, TValue> _items = [];

    public int Count => _items.Count;

    public void Create(TKey key)
    {
        TValue item = new TValue();
        item.Key = key;
        _items.Add(key, item);
    }
}

interface IIdentified<TKey>
{
    TKey Key { get; set; }
}

class Card : IIdentified<string>
{
    public string Key { get; set; } = "";
}
