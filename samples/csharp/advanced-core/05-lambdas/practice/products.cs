// Звіт про товари без жодного іменованого правила
List<Product> products =
[
    new Product("Чай", 80, 12),
    new Product("Кава", 260, 0),
    new Product("Мед", 190, 4),
    new Product("Печиво", 45, 30)
];

List<Product> inStock = products.FindAll(p => p.Quantity > 0);
inStock.Sort((a, b) => b.Price.CompareTo(a.Price));

inStock.ForEach(p => Console.WriteLine($"{p.Name,-7} {p.Price,4} x {p.Quantity}"));
Console.WriteLine($"бракує: {string.Join(", ", products.FindAll(p => p.Quantity == 0).ConvertAll(p => p.Name))}");

decimal total = 0;
inStock.ForEach(p => total += p.Price * p.Quantity);
Console.WriteLine($"на складі на {total} грн");

record Product(string Name, decimal Price, int Quantity);
