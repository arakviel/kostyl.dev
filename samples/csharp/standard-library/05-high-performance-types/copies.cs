// Кожен Substring і кожен зріз масиву — новий об'єкт, а span — ні
string line = "2026-12-13";
int sum = 0;

long start = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < 1000; i++)
{
    sum += int.Parse(line.Substring(0, 4));
}

long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"Substring: {bytes} байтів");

start = GC.GetAllocatedBytesForCurrentThread();

for (int i = 0; i < 1000; i++)
{
    sum += int.Parse(line.AsSpan(0, 4));
}

bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"AsSpan:    {bytes} байтів");
Console.WriteLine(sum);
