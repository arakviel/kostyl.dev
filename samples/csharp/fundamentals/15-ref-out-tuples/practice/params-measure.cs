// Скільки пам'яті виділяє params int[] проти params ReadOnlySpan<int>. Запускайте з -c Release.
int result = 0;
for (int i = 0; i < 20_000; i++)       // прогрів
{
    result += MaxArray(3, 9, 4);
    result += MaxSpan(3, 9, 4);
}

long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1_000_000; i++)
    result += MaxArray(3, 9, 4);
long arrayBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1_000_000; i++)
    result += MaxSpan(3, 9, 4);
long spanBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"params int[]:             {arrayBytes} Б за 1 000 000 викликів, {arrayBytes / 1_000_000.0} Б на виклик");
Console.WriteLine($"params ReadOnlySpan<int>: {spanBytes} Б за 1 000 000 викликів");
Console.WriteLine(result);

static int MaxArray(params int[] numbers)
{
    int max = numbers[0];
    foreach (int n in numbers)
        if (n > max) max = n;
    return max;
}

static int MaxSpan(params ReadOnlySpan<int> numbers)
{
    int max = numbers[0];
    foreach (int n in numbers)
        if (n > max) max = n;
    return max;
}
