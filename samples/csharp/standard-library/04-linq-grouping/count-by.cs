// CountBy та AggregateBy: підсумок за ключем без проміжних груп
string[] words = ["мама", "мила", "раму", "а", "рама", "мила", "маму", "мила"];

foreach (var (word, count) in words.CountBy(w => w).OrderByDescending(p => p.Value).ThenBy(p => p.Key).Take(3))
{
    Console.WriteLine($"{word}: {count}");
}

List<Order> orders =
[
    new("Олена", 250m),
    new("Марко", 900m),
    new("Олена", 120m)
];

var totals = orders.AggregateBy(o => o.Client, 0m, (sum, o) => sum + o.Total);

foreach (var (client, total) in totals)
{
    Console.WriteLine($"{client}: {total}");
}

record Order(string Client, decimal Total);
