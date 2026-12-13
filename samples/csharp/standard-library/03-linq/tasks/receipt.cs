// Рядки чека та підсумок
List<Item> items =
[
    new("хліб", 2, 24.50m),
    new("сир", 1, 189.00m),
    new("вода", 6, 12.00m),
    new("чай", 0, 65.00m)
];

var lines = items
    .Where(item => item.Quantity > 0)
    .Select(item => new { item.Name, Sum = item.Quantity * item.Price })
    .OrderByDescending(line => line.Sum);

foreach (var line in lines)
{
    Console.WriteLine($"{line.Name,-5}{line.Sum,8:F2}");
}

Console.WriteLine($"разом{lines.Sum(line => line.Sum),8:F2}");

record Item(string Name, int Quantity, decimal Price);
