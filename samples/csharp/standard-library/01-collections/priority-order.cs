// Однаковий пріоритет не означає порядок додавання
PriorityQueue<string, int> plain = new();
PriorityQueue<string, (int Priority, int Number)> stable = new();
int number = 0;

foreach (string client in new[] { "Анна", "Борис", "Віра", "Гліб", "Дана" })
{
    plain.Enqueue(client, 1);
    stable.Enqueue(client, (1, number++));
}

Console.Write("лише пріоритет:     ");

while (plain.Count > 0)
{
    Console.Write($"{plain.Dequeue()} ");
}

Console.Write("\nпріоритет і номер:  ");

while (stable.Count > 0)
{
    Console.Write($"{stable.Dequeue()} ");
}

Console.WriteLine();
