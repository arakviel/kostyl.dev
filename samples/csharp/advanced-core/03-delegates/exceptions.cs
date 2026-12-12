// Виняток в одному методі зупиняє решту списку
Step chain = Steps.First;
chain += Steps.Broken;
chain += Steps.Last;

try
{
    chain();
}
catch (InvalidOperationException error)
{
    Console.WriteLine($"перехоплено: {error.Message}");
}

Console.WriteLine("--- по одному");

foreach (Step step in Delegate.EnumerateInvocationList(chain))
{
    try
    {
        step();
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine($"перехоплено: {error.Message}");
    }
}

delegate void Step();

static class Steps
{
    public static void First() => Console.WriteLine("перший");

    public static void Broken() => throw new InvalidOperationException("другий зламався");

    public static void Last() => Console.WriteLine("останній");
}
