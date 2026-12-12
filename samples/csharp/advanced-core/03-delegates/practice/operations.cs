// Операцію обирає знак: словник делегатів замість switch
Dictionary<string, Func<double, double, double>> operations = new()
{
    ["+"] = Calc.Add,
    ["-"] = Calc.Subtract,
    ["^"] = Math.Pow,
    ["max"] = Math.Max
};

foreach (string line in new[] { "2 + 3", "10 - 4", "2 ^ 10", "7 max 9", "1 % 2" })
{
    string[] parts = line.Split(' ');

    if (operations.TryGetValue(parts[1], out Func<double, double, double>? operation))
    {
        double result = operation(double.Parse(parts[0]), double.Parse(parts[2]));
        Console.WriteLine($"{line} = {result}");
    }
    else
    {
        Console.WriteLine($"{line}: невідома операція");
    }
}

static class Calc
{
    public static double Add(double left, double right) => left + right;

    public static double Subtract(double left, double right) => left - right;
}
