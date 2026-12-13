// Рівень 2. Виручка за категоріями
List<Product> products =
[
    new(1, "клавіатура", "периферія", 1200m),
    new(2, "мишка", "периферія", 450m),
    new(3, "монітор", "екрани", 6800m),
    new(4, "кабель", "дрібниці", 150m),
    new(5, "проєктор", "екрани", 14000m)
];

(int ProductId, int Count)[] sales = [(1, 3), (2, 10), (3, 2), (4, 12), (2, 4), (9, 1)];

var revenue = sales
    .Join(products, s => s.ProductId, p => p.Id, (s, p) => (p.Category, Sum: s.Count * p.Price))
    .AggregateBy(row => row.Category, 0m, (total, row) => total + row.Sum)
    .OrderByDescending(pair => pair.Value);

foreach (var (category, total) in revenue)
{
    Console.WriteLine($"{category}: {total}");
}

var unsold = products.ExceptBy(sales.Select(s => s.ProductId), p => p.Id);
Console.WriteLine($"не продано: {string.Join(", ", unsold.Select(p => p.Name))}");

var unknown = sales.Select(s => s.ProductId).Except(products.Select(p => p.Id));
Console.WriteLine($"невідомі коди: {string.Join(", ", unknown)}");

record Product(int Id, string Name, string Category, decimal Price);
