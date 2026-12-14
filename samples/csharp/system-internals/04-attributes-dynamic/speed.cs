// Прямий виклик, dynamic і рефлексія (запускати з -c Release)
#:property PublishAot=false
using System.Diagnostics;
using System.Reflection;

const int Calls = 10_000_000;
Counter counter = new();
dynamic loose = counter;
MethodInfo method = typeof(Counter).GetMethod("Add")!;

Measure("прямий виклик", () =>
{
    for (int i = 0; i < Calls; i++) counter.Add(1);
});

Measure("dynamic", () =>
{
    for (int i = 0; i < Calls; i++) loose.Add(1);
});

Measure("MethodInfo.Invoke", () =>
{
    for (int i = 0; i < Calls; i++) method.Invoke(counter, [1]);
});

static void Measure(string title, Action work)
{
    work();
    long before = GC.GetAllocatedBytesForCurrentThread();
    var watch = Stopwatch.StartNew();
    work();
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
    Console.WriteLine($"{title,-18} {watch.Elapsed.TotalMilliseconds,5:F0} мс, {bytes / Calls,3} байтів на виклик");
}

class Counter
{
    private int _total;

    public int Add(int value) => _total += value;
}
