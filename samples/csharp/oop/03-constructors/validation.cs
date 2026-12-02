// Конструктор не дозволяє створити об'єкт з неправильними даними
Product? product = null;
try
{
    product = new Product("", 10m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine($"product після невдалого new: {(product is null ? "null" : "об'єкт")}");

try
{
    product = new Product("Хліб", -5m);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.ParamName} = {ex.ActualValue}");
}

product = new Product("Хліб", 25m);
Console.WriteLine(product.Describe());

class Product
{
    private string _name;
    private decimal _price;

    public Product(string name, decimal price)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        _name = name;
        _price = price;
    }

    public string Describe()
    {
        return $"«{_name}»: ціна {_price}";
    }
}
