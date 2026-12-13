// PriorityQueue: першим виходить елемент із найменшим пріоритетом
PriorityQueue<string, int> tasks = new PriorityQueue<string, int>();

tasks.Enqueue("оновити документацію", 3);
tasks.Enqueue("виправити падіння", 1);
tasks.Enqueue("переглянути код", 2);

Console.WriteLine($"кількість: {tasks.Count}, наступна: {tasks.Peek()}");

while (tasks.TryDequeue(out string? task, out int priority))
{
    Console.WriteLine($"{priority}: {task}");
}

PriorityQueue<int, int> largest = new(Comparer<int>.Create((left, right) => right.CompareTo(left)));

foreach (int number in new[] { 3, 9, 1, 7 })
{
    largest.Enqueue(number, number);
}

Console.WriteLine($"найбільше: {largest.Dequeue()}, далі: {largest.Dequeue()}");
