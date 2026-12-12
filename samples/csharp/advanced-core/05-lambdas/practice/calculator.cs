// Операції — лямбди, лічильник виконаних — захоплена змінна
int done = 0;

Dictionary<string, Func<double, double, double>> operations = new()
{
    ["+"] = (a, b) => a + b,
    ["-"] = (a, b) => a - b,
    ["*"] = (a, b) => a * b,
    ["^"] = Math.Pow
};

Action<string> run = line =>
{
    string[] parts = line.Split(' ');

    if (!operations.TryGetValue(parts[1], out var operation))
    {
        Console.WriteLine($"{line}: невідома операція");
        return;
    }

    done++;
    Console.WriteLine($"{line} = {operation(double.Parse(parts[0]), double.Parse(parts[2]))}");
};

run("2 + 3");
run("6 * 7");
run("9 % 4");
run("2 ^ 8");

Console.WriteLine($"виконано: {done}");
