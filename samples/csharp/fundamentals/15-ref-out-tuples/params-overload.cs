Console.WriteLine($"Show()        → {Out.Show()}");
Console.WriteLine($"Show(1)       → {Out.Show(1)}");
Console.WriteLine($"Show(1, 2)    → {Out.Show(1, 2)}");
Console.WriteLine($"Show([1, 2])  → {Out.Show([1, 2])}");

static class Out
{
    public static string Show(int a) => "один int";
    public static string Show(params int[] items) => $"params, {items.Length} елементів";
}
