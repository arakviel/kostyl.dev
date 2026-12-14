// Рівень 1. Калькулятор: операція з рядка стає скомпільованим делегатом
#:property PublishAot=false
using System.Linq.Expressions;

foreach (string line in new[] { "6 + 7", "20 - 5", "6 * 7", "20 / 4", "2 ^ 3" })
{
    string[] parts = line.Split(' ');

    try
    {
        Func<double, double, double> operation = Create(parts[1]);
        Console.WriteLine($"{line} = {operation(double.Parse(parts[0]), double.Parse(parts[2]))}");
    }
    catch (NotSupportedException ex)
    {
        Console.WriteLine($"{line}: {ex.Message}");
    }
}

static Func<double, double, double> Create(string sign)
{
    ParameterExpression a = Expression.Parameter(typeof(double), "a");
    ParameterExpression b = Expression.Parameter(typeof(double), "b");

    Expression body = sign switch
    {
        "+" => Expression.Add(a, b),
        "-" => Expression.Subtract(a, b),
        "*" => Expression.Multiply(a, b),
        "/" => Expression.Divide(a, b),
        _ => throw new NotSupportedException($"невідома операція {sign}")
    };

    return Expression.Lambda<Func<double, double, double>>(body, a, b).Compile();
}
