Console.WriteLine($"Min3(7, 3, 9) = {Stat.Min3(7, 3, 9)}");
Console.WriteLine($"Min3(-1, -5, 0) = {Stat.Min3(-1, -5, 0)}");
Console.WriteLine($"Min3(4, 4, 4) = {Stat.Min3(4, 4, 4)}");

static class Stat
{
    public static int Min3(int a, int b, int c) => Math.Min(a, Math.Min(b, c));
}
