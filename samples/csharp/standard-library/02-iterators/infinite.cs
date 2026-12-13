// Нескінченна послідовність: зупиняє той, хто перебирає
foreach (long number in Fibonacci())
{
    if (number > 100)
    {
        break;
    }

    Console.Write($"{number} ");
}

Console.WriteLine();

static IEnumerable<long> Fibonacci()
{
    long previous = 0;
    long current = 1;

    while (true)
    {
        yield return previous;
        (previous, current) = (current, previous + current);
    }
}
