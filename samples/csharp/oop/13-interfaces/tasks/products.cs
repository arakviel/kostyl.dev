List<Product> products = [new("сік 1 л", 48, 1), new("вода 2 л", 30, 2), new("морс 0.5 л", 35, 0.5)];
products.Sort();

foreach (Product product in products)
{
    Console.WriteLine($"{product.Name}: {product.PricePerLitre:F2} грн/л");
}

class Product : IComparable<Product>
{
    public string Name { get; }

    public double Price { get; }

    public double Litres { get; }

    public Product(string name, double price, double litres)
    {
        Name = name;
        Price = price;
        Litres = litres;
    }

    public double PricePerLitre => Price / Litres;

    public int CompareTo(Product? other) =>
        other is null ? 1 : PricePerLitre.CompareTo(other.PricePerLitre);
}
