// Скільки пам'яті виділяє створення делегата (запускайте з -c Release)
using System.Runtime.CompilerServices;

const int Calls = 100_000;
Gate gate = new Gate();
Rule stored = gate.Allows;
int total = 0;

for (int round = 1; round <= 2; round++)
{
    long before = GC.GetAllocatedBytesForCurrentThread();

    for (int i = 0; i < Calls; i++)
    {
        total += Use(Checks.IsEven, i);
    }

    long fromStatic = GC.GetAllocatedBytesForCurrentThread() - before;
    before = GC.GetAllocatedBytesForCurrentThread();

    for (int i = 0; i < Calls; i++)
    {
        total += Use(gate.Allows, i);
    }

    long fromInstance = GC.GetAllocatedBytesForCurrentThread() - before;
    before = GC.GetAllocatedBytesForCurrentThread();

    for (int i = 0; i < Calls; i++)
    {
        total += Use(stored, i);
    }

    long fromStored = GC.GetAllocatedBytesForCurrentThread() - before;

    Console.WriteLine($"прохід {round}: статичний {fromStatic}, екземпляра {fromInstance}, збережений {fromStored}");
}

Console.WriteLine(total);

[MethodImpl(MethodImplOptions.NoInlining)]
static int Use(Rule rule, int value) => rule(value) ? 1 : 0;

delegate bool Rule(int number);

static class Checks
{
    public static bool IsEven(int number) => number % 2 == 0;
}

class Gate
{
    public bool Allows(int number) => number < 10;
}
