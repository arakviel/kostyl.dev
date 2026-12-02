// this(...): конструктор викликає інший конструктор того ж класу, правила записані в одному місці
Product a = new Product("Яблука");
Product b = new Product("Груші", 41m);
Product c = new Product("Сливи", 60m, 5);

Console.WriteLine(a.Describe());
Console.WriteLine(b.Describe());
Console.WriteLine(c.Describe());

try
{
    new Product("Сливи", -1m, 5);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.ParamName}");
}

class Product
{
    private string _name;
    private decimal _price;
    private int _quantity;

    public Product(string name) : this(name, 0m, 0)
    {
    }

    public Product(string name, decimal price) : this(name, price, 0)
    {
    }

    // головний конструктор: єдине місце з перевірками й присвоєннями
    public Product(string name, decimal price, int quantity)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);
        _name = name;
        _price = price;
        _quantity = quantity;
    }

    public string Describe()
    {
        return $"«{_name}»: ціна {_price}, кількість {_quantity}";
    }
}
