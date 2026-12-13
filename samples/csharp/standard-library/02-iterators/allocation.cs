// foreach по List не виділяє пам'ять, а по тому самому списку як IEnumerable — виділяє
List<int> list = [1, 2, 3];
int sum = 0;

long start = GC.GetAllocatedBytesForCurrentThread();

for (int k = 0; k < 1000; k++)
{
    foreach (int x in list)
    {
        sum += x;
    }
}

long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"List<int>:        {bytes} байтів");

IEnumerable<int> sequence = list;
start = GC.GetAllocatedBytesForCurrentThread();

for (int k = 0; k < 1000; k++)
{
    foreach (int x in sequence)
    {
        sum += x;
    }
}

bytes = GC.GetAllocatedBytesForCurrentThread() - start;
Console.WriteLine($"IEnumerable<int>: {bytes} байтів");
Console.WriteLine(sum);
