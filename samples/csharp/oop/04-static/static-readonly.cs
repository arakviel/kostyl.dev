// static readonly: значення обчислюється під час роботи програми; const так не вміє
Console.WriteLine($"Timeout = {Limits.Timeout}");
Console.WriteLine($"Weights = {string.Join(", ", Limits.Weights)}");
Console.WriteLine($"MaxUsers = {Limits.MaxUsers}");

static class Limits
{
    public const int MaxUsers = 50;                                     // число відоме при компіляції
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30); // TimeSpan не може бути const
    public static readonly double[] Weights = [0.5, 1, 2];              // масив теж
}
