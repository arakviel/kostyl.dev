public record Product(int Id, string Name);

public record Order(int ProductId, int Quantity);

public record Catalog(List<Product> Products, List<Order> Orders)
{
    public static Catalog Create(int products, int orders)
    {
        var random = new Random(42);

        return new Catalog(
            [.. Enumerable.Range(1, products).Select(id => new Product(id, $"Товар {id}"))],
            [.. Enumerable.Range(1, orders).Select(_ => new Order(random.Next(1, products + 1), random.Next(1, 5)))]);
    }
}
