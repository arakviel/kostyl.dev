// Замір: хибний фільтр проти catch і throw; (запускайте в Release)
using System.Diagnostics;

const int Count = 20_000;

// прогрів
Measure(Filtered, 500);
Measure(Rethrown, 500);

double filtered = Measure(Filtered, Count);
double rethrown = Measure(Rethrown, Count);

Console.WriteLine($"when (false):   {filtered * 1000 / Count:F1} мкс на виняток");
Console.WriteLine($"catch + throw;: {rethrown * 1000 / Count:F1} мкс на виняток");

static double Measure(Action action, int count)
{
    Stopwatch watch = Stopwatch.StartNew();

    for (int i = 0; i < count; i++)
    {
        try
        {
            action();
        }
        catch (FormatException)
        {
        }
    }

    return watch.Elapsed.TotalMilliseconds;
}

static void Filtered()
{
    try
    {
        throw new FormatException();
    }
    catch (FormatException) when (Never())
    {
    }
}

static void Rethrown()
{
    try
    {
        throw new FormatException();
    }
    catch (FormatException)
    {
        throw;
    }
}

static bool Never() => false;
