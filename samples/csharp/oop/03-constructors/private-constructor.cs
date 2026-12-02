// Закритий конструктор і фабричні методи: об'єкт створюють лише через Parse або Free
Product parsed = Product.Parse("Яблука;33;10");
Product free = Product.Free("Листівка");
Console.WriteLine(parsed.Describe());
Console.WriteLine(free.Describe());

try
{
    Product.Parse("Яблука;багато;10");
}
catch (FormatException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}

class Product
{
    private string _name;
    private decimal _price;
    private int _quantity;

    private Product(string name, decimal price, int quantity)
    {
        _name = name;
        _price = price;
        _quantity = quantity;
    }

    public static Product Parse(string line)
    {
        string[] parts = line.Split(';');
        return new Product(parts[0], decimal.Parse(parts[1]), int.Parse(parts[2]));
    }

    public static Product Free(string name)
    {
        return new Product(name, 0m, 1);
    }

    public string Describe()
    {
        return $"«{_name}»: ціна {_price}, кількість {_quantity}";
    }
}
