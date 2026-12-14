// Дерево x => x * x * ... * x, зібране вручну
#:property PublishAot=false
using System.Linq.Expressions;

foreach (int exponent in new[] { 1, 3, 5 })
{
    Expression<Func<int, int>> power = Power(exponent);
    Console.WriteLine($"{power}  f(2) = {power.Compile()(2)}");
}

static Expression<Func<int, int>> Power(int exponent)
{
    ParameterExpression x = Expression.Parameter(typeof(int), "x");
    Expression body = x;

    for (int i = 1; i < exponent; i++)
    {
        body = Expression.Multiply(body, x);
    }

    return Expression.Lambda<Func<int, int>>(body, x);
}
