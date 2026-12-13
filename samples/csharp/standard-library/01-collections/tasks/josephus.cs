// Лічилка: кожен третій вибуває з кола
Queue<string> circle = new(["Аліна", "Богдан", "Віка", "Гнат", "Даша"]);

while (circle.Count > 1)
{
    for (int i = 0; i < 2; i++)
    {
        circle.Enqueue(circle.Dequeue());
    }

    Console.WriteLine($"вибуває {circle.Dequeue()}");
}

Console.WriteLine($"залишається {circle.Peek()}");
