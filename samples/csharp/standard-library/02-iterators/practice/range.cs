// Рівень 1. Діапазон із кроком та перевіркою аргументів під час виклику
Console.WriteLine(string.Join(" ", Numbers(10, 4, 3)));
Console.WriteLine(string.Join(" ", Numbers(5, 3, -5)));

try
{
    IEnumerable<int> bad = Numbers(1, -2, 1);
    Console.WriteLine("сюди не дійдемо");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"помилка одразу: {ex.ParamName}");
}

static IEnumerable<int> Numbers(int start, int count, int step)
{
    ArgumentOutOfRangeException.ThrowIfNegative(count);
    return Generate();

    IEnumerable<int> Generate()
    {
        for (int i = 0; i < count; i++)
        {
            yield return start + i * step;
        }
    }
}
