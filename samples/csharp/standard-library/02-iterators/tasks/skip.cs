// Пропустити перші елементи будь-якої послідовності
int[] numbers = [1, 2, 3, 4, 5];

Console.WriteLine(string.Join(" ", numbers.SkipFirst(2)));
Console.WriteLine($"[{string.Join(" ", numbers.SkipFirst(10))}]");
Console.WriteLine(string.Join("", "привіт".SkipFirst(3)));

static class SkipExtensions
{
    public static IEnumerable<T> SkipFirst<T>(this IEnumerable<T> source, int count)
    {
        foreach (T item in source)
        {
            if (count > 0)
            {
                count--;
                continue;
            }

            yield return item;
        }
    }
}
