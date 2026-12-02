// Конструктор: метод без типу результату з іменем класу; виконується під час new
Product apple = new Product("Яблука", 32.5m);
Product pear = new Product("Груші", 41m);

Console.WriteLine(apple.Describe());
Console.WriteLine(pear.Describe());

class Product
{
    private string _name;
    private decimal _price;
    private int _quantity;

    public Product(string name, decimal price)
    {
        _name = name;
        _price = price;
        _quantity = 10;             // початкова кількість для всіх нових товарів
    }

    public string Describe()
    {
        return $"«{_name}»: ціна {_price}, кількість {_quantity}";
    }
}
