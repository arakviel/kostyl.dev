// Рівень 4. Власні MyWhere, MySelect, MyTake
int checks = 0;

IEnumerable<string> result = Naturals()
    .MyWhere(n =>
    {
        checks++;
        return n % 3 == 0;
    })
    .MySelect(n => $"<{n}>")
    .MyTake(3);

Console.WriteLine($"до перебору перевірок: {checks}");
Console.WriteLine(string.Join(" ", result));
Console.WriteLine($"після перебору перевірок: {checks}");

static IEnumerable<int> Naturals()
{
    for (int i = 1; ; i++)
    {
        yield return i;
    }
}

static class MyLinq
{
    public static IEnumerable<T> MyWhere<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        foreach (T item in source)
        {
            if (predicate(item))
            {
                yield return item;
            }
        }
    }

    public static IEnumerable<TResult> MySelect<T, TResult>(this IEnumerable<T> source, Func<T, TResult> selector)
    {
        foreach (T item in source)
        {
            yield return selector(item);
        }
    }

    public static IEnumerable<T> MyTake<T>(this IEnumerable<T> source, int count)
    {
        if (count <= 0)
        {
            yield break;
        }

        foreach (T item in source)
        {
            yield return item;

            if (--count == 0)
            {
                yield break;
            }
        }
    }
}
