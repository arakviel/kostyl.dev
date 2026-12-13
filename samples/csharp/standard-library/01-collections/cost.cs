// Ціна вибору: пам'ять і час на 100 000 чисел (запускати з -c Release)
using System.Collections.Immutable;
using System.Diagnostics;

const int Count = 100_000;

long start = GC.GetAllocatedBytesForCurrentThread();
List<int> list = new();
for (int i = 0; i < Count; i++) list.Add(i);
Report("List", start);

start = GC.GetAllocatedBytesForCurrentThread();
LinkedList<int> linked = new();
for (int i = 0; i < Count; i++) linked.AddLast(i);
Report("LinkedList", start);

start = GC.GetAllocatedBytesForCurrentThread();
ImmutableList<int> immutable = ImmutableList<int>.Empty;
for (int i = 0; i < Count; i++) immutable = immutable.Add(i);
Report("ImmutableList, по одному", start);

start = GC.GetAllocatedBytesForCurrentThread();
ImmutableList<int>.Builder builder = ImmutableList.CreateBuilder<int>();
for (int i = 0; i < Count; i++) builder.Add(i);
ImmutableList<int> built = builder.ToImmutable();
Report("ImmutableList, builder", start);

Stopwatch watch = Stopwatch.StartNew();
List<int> front = new();
for (int i = 0; i < Count; i++) front.Insert(0, i);
Console.WriteLine($"вставка на початок: List {watch.Elapsed.TotalMilliseconds:F0} мс");

watch.Restart();
LinkedList<int> chain = new();
for (int i = 0; i < Count; i++) chain.AddFirst(i);
Console.WriteLine($"вставка на початок: LinkedList {watch.Elapsed.TotalMilliseconds:F0} мс");

long total = 0;
watch.Restart();
for (int round = 0; round < 100; round++) foreach (int item in list) total += item;
Console.WriteLine($"100 обходів: List {watch.Elapsed.TotalMilliseconds:F0} мс");

watch.Restart();
for (int round = 0; round < 100; round++) foreach (int item in linked) total -= item;
Console.WriteLine($"100 обходів: LinkedList {watch.Elapsed.TotalMilliseconds:F0} мс, різниця сум {total}");

watch.Restart();
Queue<int> queue = new();
for (int i = 0; i < Count; i++) queue.Enqueue(i);
while (queue.Count > 0) queue.Dequeue();
Console.WriteLine($"черга: Queue {watch.Elapsed.TotalMilliseconds:F0} мс");

watch.Restart();
List<int> fake = new();
for (int i = 0; i < Count; i++) fake.Add(i);
while (fake.Count > 0) fake.RemoveAt(0);
Console.WriteLine($"черга: List і RemoveAt(0) {watch.Elapsed.TotalMilliseconds:F0} мс");

static void Report(string name, long start) =>
    Console.WriteLine($"{name,-26}{GC.GetAllocatedBytesForCurrentThread() - start,12:N0} байтів");
