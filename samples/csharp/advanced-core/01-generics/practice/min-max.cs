int[] temperatures = [3, -7, 12, 0];
string[] names = ["Петро", "Анна", "Юрій"];
Price[] prices = [new Price(120), new Price(45), new Price(300)];

var (coldest, warmest) = MinMax(temperatures);
Console.WriteLine($"{coldest} .. {warmest}");

var (first, last) = MinMax(names);
Console.WriteLine($"{first} .. {last}");

var (cheap, expensive) = MinMax(prices);
Console.WriteLine($"{cheap.Amount} .. {expensive.Amount}");

try
{
    MinMax(Array.Empty<int>());
}
catch (ArgumentException error)
{
    Console.WriteLine(error.Message);
}

static (T Min, T Max) MinMax<T>(T[] items) where T : IComparable<T>
{
    if (items.Length == 0)
    {
        throw new ArgumentException("Масив порожній");
    }

    T min = items[0];
    T max = items[0];

    foreach (T item in items)
    {
        if (item.CompareTo(min) < 0)
        {
            min = item;
        }

        if (item.CompareTo(max) > 0)
        {
            max = item;
        }
    }

    return (min, max);
}

record Price(decimal Amount) : IComparable<Price>
{
    public int CompareTo(Price? other) => other is null ? 1 : Amount.CompareTo(other.Amount);
}
