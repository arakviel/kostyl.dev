// Конвеєр: кожен елемент проходить усі кроки, перш ніж з'явиться наступний
int[] numbers = [1, 2, 3, 4];

IEnumerable<string> result = numbers
    .Keep(n =>
    {
        Console.WriteLine($"перевірка {n}");
        return n % 2 == 0;
    })
    .Convert(n =>
    {
        Console.WriteLine($"  перетворення {n}");
        return $"<{n}>";
    });

Console.WriteLine("конвеєр побудовано");

foreach (string item in result)
{
    Console.WriteLine($"    отримано {item}");
}

static class SequenceExtensions
{
    public static IEnumerable<T> Keep<T>(this IEnumerable<T> source, Func<T, bool> condition)
    {
        foreach (T item in source)
        {
            if (condition(item))
            {
                yield return item;
            }
        }
    }

    public static IEnumerable<TResult> Convert<T, TResult>(this IEnumerable<T> source, Func<T, TResult> map)
    {
        foreach (T item in source)
        {
            yield return map(item);
        }
    }
}
