// Перегляд без виймання та видалення конкретного елемента
PriorityQueue<string, int> queue = new([("лист", 5), ("дзвінок", 2), ("звіт", 8)]);

foreach (var (element, priority) in queue.UnorderedItems)
{
    Console.WriteLine($"{element}: {priority}");
}

bool removed = queue.Remove("дзвінок", out _, out int old);
Console.WriteLine($"видалено: {removed} (пріоритет {old}), наступний: {queue.Peek()}");

Console.WriteLine(queue.EnqueueDequeue("термінове", 1));
Console.WriteLine(queue.DequeueEnqueue("архів", 9));
Console.WriteLine($"залишилось: {queue.Count}");
