// Побудова дерева вузол за вузлом: x => x * 2 + 1
#:property PublishAot=false
using System.Linq.Expressions;

ParameterExpression x = Expression.Parameter(typeof(int), "x");

Expression body = Expression.Add(
    Expression.Multiply(x, Expression.Constant(2)),
    Expression.Constant(1));

Expression<Func<int, int>> tree = Expression.Lambda<Func<int, int>>(body, x);

Console.WriteLine(tree);
Console.WriteLine(tree.Compile()(5));

try
{
    Expression.Add(x, Expression.Constant(1.5));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

Expression converted = Expression.Add(Expression.Convert(x, typeof(double)), Expression.Constant(1.5));
Console.WriteLine(converted);
