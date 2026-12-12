// Скільки пам'яті виділяє порівняння через IComparable і IComparable<T> (запускайте з -c Release)
using System.Runtime.CompilerServices;

const int Calls = 100_000;
int sum = 0;

long before = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < Calls; i++)
{
    sum += CompareWithObject(i, Calls / 2);
}

Console.WriteLine($"IComparable:    {GC.GetAllocatedBytesForCurrentThread() - before} байтів");

before = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < Calls; i++)
{
    sum += CompareWithT(i, Calls / 2);
}

Console.WriteLine($"IComparable<T>: {GC.GetAllocatedBytesForCurrentThread() - before} байтів");
Console.WriteLine(sum);

[MethodImpl(MethodImplOptions.NoInlining)]
static int CompareWithObject<T>(T left, T right) where T : IComparable => left.CompareTo(right);

[MethodImpl(MethodImplOptions.NoInlining)]
static int CompareWithT<T>(T left, T right) where T : IComparable<T> => left.CompareTo(right);
