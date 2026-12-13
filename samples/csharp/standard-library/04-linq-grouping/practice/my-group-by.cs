// Рівень 4. Власне групування зі збереженням порядку ключів
string[] words = ["лис", "кіт", "лев", "рак", "кит", "лама"];

foreach (var (key, items) in words.MyGroupBy(w => w[0]))
{
    Console.WriteLine($"{key}: {string.Join(", ", items)}");
}

Console.WriteLine(string.Join(" ", words.GroupBy(w => w[0]).Select(g => g.Key)));

static class MyLinq
{
    public static IEnumerable<(TKey Key, IReadOnlyList<T> Items)> MyGroupBy<T, TKey>(
        this IEnumerable<T> source, Func<T, TKey> keySelector)
        where TKey : notnull
    {
        Dictionary<TKey, List<T>> groups = new();
        List<TKey> order = new();

        foreach (T item in source)
        {
            TKey key = keySelector(item);

            if (!groups.TryGetValue(key, out List<T>? items))
            {
                items = new();
                groups.Add(key, items);
                order.Add(key);
            }

            items.Add(item);
        }

        foreach (TKey key in order)
        {
            yield return (key, groups[key]);
        }
    }
}
