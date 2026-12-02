using System.Globalization;

if (args.Length != 3)
{
    Console.Error.WriteLine($"calc: очікується 3 аргументи, отримано {args.Length}. Використання: calc <число> <+|-|x|/> <число>");
    return 2;
}

if (!double.TryParse(args[0], CultureInfo.InvariantCulture, out double left) ||
    !double.TryParse(args[2], CultureInfo.InvariantCulture, out double right))
{
    Console.Error.WriteLine("calc: операнди мають бути числами (десяткова крапка)");
    return 3;
}

double? result = args[1] switch
{
    "+" => left + right,
    "-" => left - right,
    "x" or "*" => left * right,
    "/" when right != 0 => left / right,
    _ => null,
};

if (result is null)
{
    Console.Error.WriteLine($"calc: невідома операція або ділення на нуль: {args[1]}");
    return 4;
}
Console.WriteLine(result.Value.ToString(CultureInfo.InvariantCulture));
return 0;
