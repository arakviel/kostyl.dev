// Квадрати, менші за межу
Console.WriteLine(string.Join(" ", SquaresBelow(50)));
Console.WriteLine($"[{string.Join(" ", SquaresBelow(1))}]");

static IEnumerable<int> SquaresBelow(int limit)
{
    for (int i = 1; ; i++)
    {
        if (i * i >= limit)
        {
            yield break;
        }

        yield return i * i;
    }
}
