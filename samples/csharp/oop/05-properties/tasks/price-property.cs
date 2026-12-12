// Розв'язок «Спробуйте: ціна без від'ємних значень»
Product product = new Product(250m);
Console.WriteLine($"ціна: {product.Price:F2}");

product.Price = 199.50m;
Console.WriteLine($"ціна: {product.Price:F2}");

try
{
    product.Price = -5m;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відхилено: {ex.ActualValue}");
}

Console.WriteLine($"ціна: {product.Price:F2}");

class Product
{
    private decimal _price;

    public Product(decimal price)
    {
        Price = price;
    }

    public decimal Price
    {
        get { return _price; }
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            _price = value;
        }
    }
}
