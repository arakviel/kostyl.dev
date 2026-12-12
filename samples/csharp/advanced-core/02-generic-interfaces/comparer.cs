// Порядок передають окремим об'єктом: той самий метод, різні правила
string[] animals = ["кіт", "носоріг", "ос"];

Console.WriteLine(Max(animals, Comparer<string>.Default));
Console.WriteLine(Max(animals, new ByLength()));

static T Max<T>(T[] items, IComparer<T> comparer)
{
    T best = items[0];

    foreach (T item in items)
    {
        if (comparer.Compare(item, best) > 0)
        {
            best = item;
        }
    }

    return best;
}

class ByLength : IComparer<string>
{
    public int Compare(string? left, string? right) => (left?.Length ?? 0).CompareTo(right?.Length ?? 0);
}
