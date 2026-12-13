// Та сама послідовність з yield return
foreach (int number in Countdown(3))
{
    Console.Write($"{number} ");
}

Console.WriteLine();

static IEnumerable<int> Countdown(int start)
{
    for (int i = start; i > 0; i--)
    {
        yield return i;
    }
}
