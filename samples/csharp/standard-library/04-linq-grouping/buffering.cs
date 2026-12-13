// Одні оператори віддають елемент одразу, інші спочатку читають усе
Console.WriteLine("Where:");
Console.WriteLine($"  перший: {Source().Where(n => n > 0).First()}");

Console.WriteLine("OrderBy:");
Console.WriteLine($"  перший: {Source().OrderBy(n => n).First()}");

Console.WriteLine("GroupBy:");
Console.WriteLine($"  перший ключ: {Source().GroupBy(n => n % 2).First().Key}");

static IEnumerable<int> Source()
{
    foreach (int n in new[] { 3, 1, 2 })
    {
        Console.WriteLine($"  читаємо {n}");
        yield return n;
    }
}
