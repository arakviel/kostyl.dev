// Як елементи лежать у масиві PriorityQueue
PriorityQueue<int, int> queue = new();

foreach (int number in new[] { 50, 40, 30, 20, 10, 60, 5 })
{
    queue.Enqueue(number, number);
}

Console.Write("у масиві:  ");

foreach (var (element, _) in queue.UnorderedItems)
{
    Console.Write($"{element} ");
}

Console.Write("\nвиймання:  ");

while (queue.Count > 0)
{
    Console.Write($"{queue.Dequeue()} ");
}

Console.WriteLine();
