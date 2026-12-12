// Один null у сумі робить усю суму null
int?[] points = [10, null, 5];

int? total = 0;
foreach (int? point in points)
{
    total += point;
}

Console.WriteLine($"total += point      : {total?.ToString() ?? "null"}");

total = 0;
foreach (int? point in points)
{
    total += point ?? 0;
}

Console.WriteLine($"total += point ?? 0 : {total}");
