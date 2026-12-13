// SortedSet: унікальні значення в порядку зростання
SortedSet<int> scores = [50, 10, 40, 20, 30, 20];

Console.WriteLine($"{string.Join(", ", scores)}; мін. {scores.Min}, макс. {scores.Max}");

SortedSet<int> middle = scores.GetViewBetween(15, 40);
Console.WriteLine($"від 15 до 40: {string.Join(", ", middle)}");

scores.Add(25);
Console.WriteLine($"після Add(25): {string.Join(", ", middle)}");

Console.Write("за спаданням:");

foreach (int score in scores.Reverse())
{
    Console.Write($" {score}");
}

Console.WriteLine();
