// Новий масив щоразу проти пулу (запускати з -c Release)
using System.Buffers;

const int Rounds = 1000;
const int Size = 100_000;
long checksum = 0;

long start = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < Rounds; i++)
{
    byte[] buffer = new byte[Size];
    buffer[i] = 1;
    checksum += buffer[i];
}

long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"new:       {bytes,13:N0} байтів, збирань: {GC.CollectionCount(0)}");

int before = GC.CollectionCount(0);
start = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < Rounds; i++)
{
    byte[] buffer = ArrayPool<byte>.Shared.Rent(Size);
    buffer[i] = 1;
    checksum += buffer[i];
    ArrayPool<byte>.Shared.Return(buffer);
}

bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"ArrayPool: {bytes,13:N0} байтів, збирань: {GC.CollectionCount(0) - before}");
Console.WriteLine(checksum);
