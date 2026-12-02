// Перевантажені конструктори: кожен варіант повторює однакові присвоєння
Product a = new Product("Яблука");
Product b = new Product("Груші", 41m);
Product c = new Product("Сливи", 60m, 5);

Console.WriteLine(a.Describe());
Console.WriteLine(b.Describe());
Console.WriteLine(c.Describe());

class Product
{
    private string _name;
    private decimal _price;
    private int _quantity;

    public Product(string name)
    {
        _name = name;
        _price = 0;
        _quantity = 0;
    }

    public Product(string name, decimal price)
    {
        _name = name;
        _price = price;
        _quantity = 0;
    }

    public Product(string name, decimal price, int quantity)
    {
        _name = name;
        _price = price;
        _quantity = quantity;
    }

    public string Describe()
    {
        return $"«{_name}»: ціна {_price}, кількість {_quantity}";
    }
}
