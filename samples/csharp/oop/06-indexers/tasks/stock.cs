// Розв'язок «Спробуйте: склад»
Stock stock = new Stock();
stock["яблука"] = 10;
stock["груші"] = 4;
stock["яблука"] += 5;
stock["сливи"] += 2;

Console.WriteLine($"яблука: {stock["яблука"]}");
Console.WriteLine($"сливи: {stock["сливи"]}");
Console.WriteLine($"вишні: {stock["вишні"]}");

class Stock
{
    private readonly Dictionary<string, int> _items = [];

    public int this[string product]
    {
        get => _items.TryGetValue(product, out int count) ? count : 0;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _items[product] = value;
        }
    }
}
