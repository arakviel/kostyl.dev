// Рівень 3. Замовлення з позиціями
List<Order> orders =
[
    new(1, "Олена", [new("клавіатура", 1, 1200m), new("мишка", 2, 450m)]),
    new(2, "Марко", [new("монітор", 1, 6800m)]),
    new(3, "Ірина", [new("кабель", 3, 150m), new("мишка", 1, 450m)])
];

IEnumerable<string> products = orders
    .SelectMany(o => o.Lines)
    .Select(line => line.Product)
    .Distinct()
    .Order();

Console.WriteLine($"товари: {string.Join(", ", products)}");

var totals = orders
    .Select(o => new { o.Id, o.Client, Total = o.Lines.Sum(line => line.Count * line.Price) })
    .OrderByDescending(o => o.Total)
    .ToList();

foreach (var order in totals)
{
    Console.WriteLine($"№{order.Id} {order.Client}: {order.Total}");
}

IEnumerable<string> withMouse =
    from o in orders
    from line in o.Lines
    where line.Product == "мишка"
    select o.Client;

Console.WriteLine($"купували мишку: {string.Join(", ", withMouse)}");

record Line(string Product, int Count, decimal Price);

record Order(int Id, string Client, List<Line> Lines);
