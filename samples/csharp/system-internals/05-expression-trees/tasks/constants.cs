// Порахувати константи й параметри в дереві
#:property PublishAot=false
using System.Linq.Expressions;

Expression<Func<int, int, int>> tree = (a, b) => a * 10 + b * 100 - a + 7;

Counter counter = new();
counter.Visit(tree.Body);

Console.WriteLine($"констант: {counter.Constants}, звертань до параметрів: {counter.Parameters}");

class Counter : ExpressionVisitor
{
    public int Constants { get; private set; }

    public int Parameters { get; private set; }

    protected override Expression VisitConstant(ConstantExpression node)
    {
        Constants++;
        return base.VisitConstant(node);
    }

    protected override Expression VisitParameter(ParameterExpression node)
    {
        Parameters++;
        return base.VisitParameter(node);
    }
}
