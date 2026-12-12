// Обгортка, що запам'ятовує вже обчислене
int computations = 0;

Func<int, long> slowSquare = n =>
{
    computations++;
    return (long)n * n;
};

Func<int, long> square = Cache.Wrap(slowSquare);

Console.WriteLine(square(12));
Console.WriteLine(square(12));
Console.WriteLine(square(5));
Console.WriteLine(square(12));
Console.WriteLine($"обчислень: {computations}");

static class Cache
{
    public static Func<int, long> Wrap(Func<int, long> compute)
    {
        Dictionary<int, long> known = new Dictionary<int, long>();

        return n =>
        {
            if (!known.TryGetValue(n, out long result))
            {
                result = compute(n);
                known[n] = result;
            }

            return result;
        };
    }
}
