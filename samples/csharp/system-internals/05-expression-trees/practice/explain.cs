// Рівень 4. Пояснення формули словами
#:property PublishAot=false
using System.Linq.Expressions;

Expression<Func<double, double, double>> area = (width, height) => width * height;
Expression<Func<double, double>> fahrenheit = c => c * 9 / 5 + 32;

Console.WriteLine(Explain.Text(area.Body));
Console.WriteLine(Explain.Text(fahrenheit.Body));

static class Explain
{
    public static string Text(Expression node) => node switch
    {
        ParameterExpression p => p.Name!,
        ConstantExpression c => $"{c.Value}",
        BinaryExpression b => $"{Verb(b.NodeType)}({Text(b.Left)}, {Text(b.Right)})",
        _ => throw new NotSupportedException(node.NodeType.ToString())
    };

    private static string Verb(ExpressionType type) => type switch
    {
        ExpressionType.Add => "додати",
        ExpressionType.Subtract => "відняти",
        ExpressionType.Multiply => "помножити",
        ExpressionType.Divide => "поділити",
        _ => throw new NotSupportedException(type.ToString())
    };
}
