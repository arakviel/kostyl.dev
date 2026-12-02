// Поглиблений розділ: рекурсія без базового випадку
Console.WriteLine("початок");
Dive(1);

static void Dive(int depth)
{
    if (depth % 5000 == 0)
        Console.WriteLine($"глибина {depth}");
    Dive(depth + 1);
}
