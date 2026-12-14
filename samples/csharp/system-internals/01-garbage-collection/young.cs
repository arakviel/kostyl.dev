// Короткоживучі об'єкти прибирає покоління 0, довгоживучі доходять до покоління 2
using System.Diagnostics;

Measure("короткоживучі", () =>
{
    for (int i = 0; i < 2_000_000; i++)
    {
        byte[] temp = new byte[100];
        temp[0] = 1;
    }
});

List<byte[]> kept = new();

Measure("довгоживучі", () =>
{
    for (int i = 0; i < 2_000_000; i++)
    {
        kept.Add(new byte[100]);
    }
});

static void Measure(string title, Action work)
{
    int gen0 = GC.CollectionCount(0);
    int gen1 = GC.CollectionCount(1);
    int gen2 = GC.CollectionCount(2);
    TimeSpan pause = GC.GetTotalPauseDuration();
    var watch = Stopwatch.StartNew();

    work();

    Console.WriteLine($"{title}: {watch.ElapsedMilliseconds} мс, паузи {(GC.GetTotalPauseDuration() - pause).TotalMilliseconds:F0} мс");
    Console.WriteLine($"  збирань: gen0 {GC.CollectionCount(0) - gen0}, gen1 {GC.CollectionCount(1) - gen1}, gen2 {GC.CollectionCount(2) - gen2}");
}
