// Рівень 1. Звіт про покоління трьох об'єктів
(string Name, object Value)[] items =
[
    ("малий масив", new int[10]),
    ("великий масив", new int[100_000]),
    ("рядок", new string('x', 20))
];

Print("одразу");
GC.Collect();
Print("після збирання");
GC.Collect();
Print("після другого");

void Print(string title)
{
    var generations = items.Select(item => $"{item.Name}: {GC.GetGeneration(item.Value)}");
    Console.WriteLine($"{title,-15} {string.Join(", ", generations)}");
}
