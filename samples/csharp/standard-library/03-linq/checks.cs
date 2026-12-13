// Так чи ні та скільки
int[] scores = [91, 68, 84, 59];
int[] empty = [];

Console.WriteLine(scores.Any(s => s < 60));
Console.WriteLine(scores.All(s => s >= 60));
Console.WriteLine(scores.Contains(84));
Console.WriteLine(scores.Count(s => s >= 75));
Console.WriteLine($"порожня: Any {empty.Any()}, All {empty.All(s => s > 0)}");

Console.WriteLine($"Sum {scores.Sum()}, Min {scores.Min()}, Max {scores.Max()}, Average {scores.Average()}");
Console.WriteLine($"Sum порожньої: {empty.Sum()}");

try
{
    Console.WriteLine(empty.Max());
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Max порожньої: {ex.Message}");
}
