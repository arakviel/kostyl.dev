// Скільки пам'яті виділяють лямбди (запускайте з -c Release)
using System.Runtime.CompilerServices;

const int Calls = 100_000;
int total = 0;

for (int round = 1; round <= 2; round++)
{
    long before = GC.GetAllocatedBytesForCurrentThread();

    for (int i = 0; i < Calls; i++)
    {
        total += Use(x => x > 5, i);
    }

    long noCapture = GC.GetAllocatedBytesForCurrentThread() - before;
    int limit = 5;
    before = GC.GetAllocatedBytesForCurrentThread();

    for (int i = 0; i < Calls; i++)
    {
        total += Use(x => x > limit, i);
    }

    long outer = GC.GetAllocatedBytesForCurrentThread() - before;
    before = GC.GetAllocatedBytesForCurrentThread();

    for (int i = 0; i < Calls; i++)
    {
        int inner = 5;
        total += Use(x => x > inner, i);
    }

    long perIteration = GC.GetAllocatedBytesForCurrentThread() - before;

    Console.WriteLine($"прохід {round}: без захоплення {noCapture}, зовнішня змінна {outer}, змінна в циклі {perIteration}");
}

Console.WriteLine(total);

[MethodImpl(MethodImplOptions.NoInlining)]
static int Use(Func<int, bool> rule, int value) => rule(value) ? 1 : 0;
