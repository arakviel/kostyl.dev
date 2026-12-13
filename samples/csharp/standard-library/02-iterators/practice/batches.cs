// Рівень 2. Розбиття послідовності на пакети
foreach (List<int> batch in Batches(Numbers(), 3))
{
    Console.WriteLine($"пакет: {string.Join(", ", batch)}");
}

static IEnumerable<int> Numbers()
{
    for (int i = 1; i <= 7; i++)
    {
        Console.WriteLine($"  читаємо {i}");
        yield return i;
    }
}

static IEnumerable<List<T>> Batches<T>(IEnumerable<T> source, int size)
{
    List<T> batch = new(size);

    foreach (T item in source)
    {
        batch.Add(item);

        if (batch.Count == size)
        {
            yield return batch;
            batch = new(size);
        }
    }

    if (batch.Count > 0)
    {
        yield return batch;
    }
}
