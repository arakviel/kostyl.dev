// Ціна побудови та виклику (запускати з -c Release)
#:property PublishAot=false
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;

const int Calls = 10_000_000;
Counter counter = new();
MethodInfo method = typeof(Counter).GetMethod("Add")!;

Expression<Func<Counter, int, int>> tree = (c, v) => c.Add(v);
Func<Counter, int, int> compiled = tree.Compile();

Measure("прямий виклик", Calls, () =>
{
    for (int i = 0; i < Calls; i++) counter.Add(1);
});

Measure("скомпільоване дерево", Calls, () =>
{
    for (int i = 0; i < Calls; i++) compiled(counter, 1);
});

Measure("MethodInfo.Invoke", Calls, () =>
{
    for (int i = 0; i < Calls; i++) method.Invoke(counter, [1]);
});

Measure("Compile щоразу", 1000, () =>
{
    for (int i = 0; i < 1000; i++) tree.Compile()(counter, 1);
});

static void Measure(string title, int calls, Action work)
{
    work();
    var watch = Stopwatch.StartNew();
    work();
    double nanoseconds = watch.Elapsed.TotalNanoseconds / calls;
    Console.WriteLine($"{title,-21} {nanoseconds,9:F1} нс на виклик");
}

class Counter
{
    private int _total;

    public int Add(int value) => _total += value;
}
