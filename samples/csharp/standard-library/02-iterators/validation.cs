// Перевірка аргументу в ітераторі спрацьовує не там, де чекають
Try("у самому ітераторі", () => Lazy(-1));
Try("обгортка + локальний ітератор", () => Eager(-1));

static void Try(string title, Func<IEnumerable<int>> create)
{
    Console.WriteLine(title);

    try
    {
        IEnumerable<int> items = create();
        Console.WriteLine("  виклик пройшов");

        foreach (int item in items)
        {
            Console.WriteLine(item);
        }
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"  виняток: {ex.ParamName}");
    }
}

static IEnumerable<int> Lazy(int count)
{
    ArgumentOutOfRangeException.ThrowIfNegative(count);

    for (int i = 0; i < count; i++)
    {
        yield return i;
    }
}

static IEnumerable<int> Eager(int count)
{
    ArgumentOutOfRangeException.ThrowIfNegative(count);
    return Items();

    IEnumerable<int> Items()
    {
        for (int i = 0; i < count; i++)
        {
            yield return i;
        }
    }
}
