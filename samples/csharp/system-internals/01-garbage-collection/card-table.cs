// Збирання покоління 0 не читає всю стару купу (запускати з -c Release)
using System.Diagnostics;

List<object?[]> old = new();

for (int i = 0; i < 2_000_000; i++)
{
    old.Add(new object?[1]);
}

GC.Collect();
GC.Collect();
Console.WriteLine($"старі об'єкти в поколінні {GC.GetGeneration(old[0])}");

old[0][0] = new byte[10];
GC.Collect(0);
Console.WriteLine($"молодий, записаний у старий, вцілів: покоління {GC.GetGeneration(old[0][0]!)}");

Console.WriteLine($"gen0: {Average(0):F2} мс");
Console.WriteLine($"gen2: {Average(2):F2} мс");
GC.KeepAlive(old);

static double Average(int generation)
{
    var watch = Stopwatch.StartNew();

    for (int i = 0; i < 20; i++)
    {
        GC.Collect(generation);
    }

    return watch.Elapsed.TotalMilliseconds / 20;
}
