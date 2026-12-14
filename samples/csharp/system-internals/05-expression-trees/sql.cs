// Переклад дерева на іншу мову: умова SQL
#:property PublishAot=false
using System.Linq.Expressions;

int limit = 1000;

Console.WriteLine(Sql.Where<Product>(p => p.Price > limit && p.Count > 0));
Console.WriteLine(Sql.Where<Product>(p => p.Title == "Миша" || p.Price < 500));

record Product(string Title, int Price, int Count);

static class Sql
{
    public static string Where<T>(Expression<Func<T, bool>> condition) => "WHERE " + Translate(condition.Body);

    private static string Translate(Expression node) => node switch
    {
        BinaryExpression b => $"({Translate(b.Left)} {Operator(b.NodeType)} {Translate(b.Right)})",
        MemberExpression { Expression: ParameterExpression } m => m.Member.Name,
        ConstantExpression c => Literal(c.Value),
        MemberExpression m => Literal(Expression.Lambda(m).Compile().DynamicInvoke()),
        _ => throw new NotSupportedException(node.NodeType.ToString())
    };

    private static string Operator(ExpressionType type) => type switch
    {
        ExpressionType.AndAlso => "AND",
        ExpressionType.OrElse => "OR",
        ExpressionType.Equal => "=",
        ExpressionType.GreaterThan => ">",
        ExpressionType.LessThan => "<",
        _ => throw new NotSupportedException(type.ToString())
    };

    private static string Literal(object? value) => value is string text ? $"'{text.Replace("'", "''")}'" : $"{value}";
}
