// field — поле, яке компілятор створив для цієї властивості
Product product = new Product();
product.Name = "   Ноутбук  ";
product.Price = 32999.99m;
Console.WriteLine($"[{product.Name}] {product.Price:F2}");

try
{
    product.Price = -1m;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відхилено: {ex.ActualValue}");
}

Console.WriteLine($"[{product.Name}] {product.Price:F2}");

class Product
{
    public string Name
    {
        get;
        set => field = value.Trim();
    } = "";

    public decimal Price
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }
}
