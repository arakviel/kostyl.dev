// Скільки пам'яті коштує мільйон чисел у колекції з object і в List<int>
using System.Collections;

const int Count = 1_000_000;

long before = GC.GetAllocatedBytesForCurrentThread();
ArrayList objects = new ArrayList(Count);

for (int i = 0; i < Count; i++)
{
    objects.Add(i); // boxing: кожне число стає об'єктом у купі
}

long objectBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
List<int> numbers = new List<int>(Count);

for (int i = 0; i < Count; i++)
{
    numbers.Add(i); // число лежить у масиві самого списку
}

long numberBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"ArrayList: {objectBytes} байтів");
Console.WriteLine($"List<int>: {numberBytes} байтів");
