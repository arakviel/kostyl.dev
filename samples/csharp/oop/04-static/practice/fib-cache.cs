Console.WriteLine($"Fibonacci.Get(10) = {Fibonacci.Get(10)}, обчислень: {Fibonacci.Computed()}");
Console.WriteLine($"Fibonacci.Get(50) = {Fibonacci.Get(50)}, обчислень: {Fibonacci.Computed()}");
Console.WriteLine($"Fibonacci.Get(50) ще раз = {Fibonacci.Get(50)}, обчислень: {Fibonacci.Computed()}");
Console.WriteLine($"у кеші: {Fibonacci.CacheSize()}");

static class Fibonacci
{
    private static readonly Dictionary<int, long> _cache = [];
    private static int _computed;

    static Fibonacci()
    {
        _cache[0] = 0;
        _cache[1] = 1;
    }

    public static long Get(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        if (_cache.TryGetValue(n, out long known))
        {
            return known;
        }
        _computed++;
        long value = Get(n - 1) + Get(n - 2);
        _cache[n] = value;
        return value;
    }

    public static int Computed() => _computed;

    public static int CacheSize() => _cache.Count;
}
