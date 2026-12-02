Console.WriteLine($"Average([1, 2, 4])        → {Stat.Average([1, 2, 4])}");
Console.WriteLine($"Average([1.5, 2.5])       → {Stat.Average([1.5, 2.5])}");
Console.WriteLine($"Average(1, 2)             → {Stat.Average(1, 2)}");
Console.WriteLine($"Average(1, 2.5)           → {Stat.Average(1, 2.5)}");
Console.WriteLine($"Average(1L, 2)            → {Stat.Average(1L, 2)}");
Console.WriteLine($"Average(1f, 2f)           → {Stat.Average(1f, 2f)}");

static class Stat
{
    public static string Average(int[] items) => $"int[]: {(double)items.Sum() / items.Length}";
    public static string Average(double[] items) => $"double[]: {items.Sum() / items.Length}";
    public static string Average(int a, int b) => $"int, int: {(a + b) / 2}";
    public static string Average(double a, double b) => $"double, double: {(a + b) / 2}";
}
