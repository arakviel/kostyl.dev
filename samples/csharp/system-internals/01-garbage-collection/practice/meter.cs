// Рівень 4. Вимірювач навантаження на GC
using System.Text;

const int Count = 10_000;

GcReport concat = Measure(() =>
{
    string text = "";

    for (int i = 0; i < Count; i++)
    {
        text += "x";
    }
});

GcReport builder = Measure(() =>
{
    StringBuilder text = new();

    for (int i = 0; i < Count; i++)
    {
        text.Append('x');
    }

    string result = text.ToString();
});

Console.WriteLine($"+=:            {concat.Allocated / 1_000_000} МБ, збирань gen0: більше нуля — {concat.Gen0 > 0}");
Console.WriteLine($"StringBuilder: {builder.Allocated / 1_000} КБ, збирань gen0: {builder.Gen0}");

static GcReport Measure(Action work)
{
    GC.Collect();
    int gen0 = GC.CollectionCount(0);
    long start = GC.GetAllocatedBytesForCurrentThread();

    work();

    return new GcReport(GC.GetAllocatedBytesForCurrentThread() - start, GC.CollectionCount(0) - gen0);
}

record GcReport(long Allocated, int Gen0);
