// Поглиблений розділ: params int[] проти params ReadOnlySpan<int> (C# 13)
int total = 0;
for (int i = 0; i < 20_000; i++)    // прогрів: JIT і перший прохід не мають потрапити в замір
{
    total += SumArray(1, 2, 3);
    total += SumSpan(1, 2, 3);
}

long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 100_000; i++)
    total += SumArray(1, 2, 3);
long arrayBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 100_000; i++)
    total += SumSpan(1, 2, 3);
long spanBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"params int[]:               100 000 викликів — {arrayBytes} Б");
Console.WriteLine($"params ReadOnlySpan<int>:   100 000 викликів — {spanBytes} Б");
Console.WriteLine(total);

static int SumArray(params int[] numbers)
{
    int sum = 0;
    foreach (int n in numbers)
        sum += n;
    return sum;
}

static int SumSpan(params ReadOnlySpan<int> numbers)
{
    int sum = 0;
    foreach (int n in numbers)
        sum += n;
    return sum;
}
