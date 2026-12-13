// foreach потрібен лише метод GetEnumerator, навіть якщо це метод розширення
foreach (int i in 0..5)
{
    Console.Write($"{i} ");
}

Console.WriteLine();

static class RangeExtensions
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (int i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}
