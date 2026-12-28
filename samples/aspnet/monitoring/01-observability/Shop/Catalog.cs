namespace Shop;

public sealed record Product(int Id, string Name, decimal Price);

public static class Catalog
{
    public static readonly Product[] Products =
    [
        new(1, "Клавіатура", 2400m),
        new(2, "Миша", 900m),
        new(3, "Монітор", 8700m),
    ];

    public static Product? Find(int id) => Array.Find(Products, product => product.Id == id);
}
