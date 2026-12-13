// Рівень 4. Злиття двох відсортованих послідовностей, навіть нескінченних
int count = 0;

foreach (int value in Merge(Multiples(3), Multiples(5)))
{
    Console.Write($"{value} ");

    if (++count == 10)
    {
        break;
    }
}

Console.WriteLine();
Console.WriteLine(string.Join(" ", Merge([1, 4, 9], [2, 3, 10, 11])));

static IEnumerable<int> Multiples(int step)
{
    for (int i = step; ; i += step)
    {
        yield return i;
    }
}

static IEnumerable<int> Merge(IEnumerable<int> first, IEnumerable<int> second)
{
    IEnumerator<int> a = first.GetEnumerator();
    IEnumerator<int> b = second.GetEnumerator();

    try
    {
        bool hasA = a.MoveNext();
        bool hasB = b.MoveNext();

        while (hasA || hasB)
        {
            if (hasA && (!hasB || a.Current <= b.Current))
            {
                yield return a.Current;
                hasA = a.MoveNext();
            }
            else
            {
                yield return b.Current;
                hasB = b.MoveNext();
            }
        }
    }
    finally
    {
        a.Dispose();
        b.Dispose();
    }
}
