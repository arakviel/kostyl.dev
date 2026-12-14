// ExpressionVisitor: перебудова дерева
#:property PublishAot=false
using System.Linq.Expressions;

Expression<Func<int, int, int>> source = (a, b) => (a + b) * (a + 1);
Expression result = new PlusToMinus().Visit(source);

Console.WriteLine(source);
Console.WriteLine(result);
Console.WriteLine(source.Compile()(5, 2));
Console.WriteLine(((Expression<Func<int, int, int>>)result).Compile()(5, 2));

class PlusToMinus : ExpressionVisitor
{
    protected override Expression VisitBinary(BinaryExpression node)
    {
        if (node.NodeType != ExpressionType.Add)
        {
            return base.VisitBinary(node);
        }

        return Expression.Subtract(Visit(node.Left), Visit(node.Right));
    }
}
