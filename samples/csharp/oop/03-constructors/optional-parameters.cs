// Необов'язкові параметри замінюють частину перевантажених конструкторів
Product a = new Product("Яблука");
Product b = new Product("Груші", 41m);
Product c = new Product("Сливи", quantity: 5);

Console.WriteLine(a.Describe());
Console.WriteLine(b.Describe());
Console.WriteLine(c.Describe());

class Product
{
    private string _name;
    private decimal _price;
    private int _quantity;

    public Product(string name, decimal price = 0m, int quantity = 0)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        _name = name;
        _price = price;
        _quantity = quantity;
    }

    public string Describe()
    {
        return $"«{_name}»: ціна {_price}, кількість {_quantity}";
    }
}
