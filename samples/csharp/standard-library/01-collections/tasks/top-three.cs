// Три найбільші значення потоку з чергою на три місця
PriorityQueue<int, int> best = new();

foreach (int value in new[] { 41, 7, 93, 15, 88, 62, 3, 99, 50 })
{
    best.Enqueue(value, value);

    if (best.Count > 3)
    {
        best.Dequeue();
    }
}

while (best.TryDequeue(out int number, out _))
{
    Console.WriteLine(number);
}
