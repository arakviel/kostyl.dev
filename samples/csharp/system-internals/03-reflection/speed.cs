// Скільки коштує виклик через рефлексію (запускати з -c Release)
#:property PublishAot=false
using System.Diagnostics;
using System.Reflection;

const int Calls = 10_000_000;
Counter counter = new();
MethodInfo method = typeof(Counter).GetMethod("Add")!;
Func<Counter, int, int> call = method.CreateDelegate<Func<Counter, int, int>>();

Measure("прямий виклик", () =>
{
    for (int i = 0; i < Calls; i++) counter.Add(1);
});

Measure("делегат", () =>
{
    for (int i = 0; i < Calls; i++) call(counter, 1);
});

Measure("MethodInfo.Invoke", () =>
{
    for (int i = 0; i < Calls; i++) method.Invoke(counter, [1]);
});

Measure("GetMethod + Invoke", () =>
{
    for (int i = 0; i < Calls; i++) typeof(Counter).GetMethod("Add")!.Invoke(counter, [1]);
});

static void Measure(string title, Action work)
{
    work();
    long before = GC.GetAllocatedBytesForCurrentThread();
    var watch = Stopwatch.StartNew();
    work();
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
    Console.WriteLine($"{title,-19} {watch.Elapsed.TotalMilliseconds,5:F0} мс, {bytes / Calls,3} байтів на виклик");
}

class Counter
{
    private int _total;

    public int Add(int value) => _total += value;
}
