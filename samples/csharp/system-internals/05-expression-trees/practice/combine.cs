// Рівень 3. Поєднання двох умов через AND і OR
#:property PublishAot=false
using System.Linq.Expressions;

Expression<Func<int, bool>> even = x => x % 2 == 0;
Expression<Func<int, bool>> big = y => y > 5;

int[] numbers = [1, 2, 4, 7, 8, 10];

Print(Combine.And(even, big));
Print(Combine.Or(even, big));

void Print(Expression<Func<int, bool>> condition)
{
    Console.WriteLine($"{condition}: {string.Join(" ", numbers.Where(condition.Compile()))}");
}

static class Combine
{
    public static Expression<Func<T, bool>> And<T>(Expression<Func<T, bool>> left, Expression<Func<T, bool>> right) =>
        Join(left, right, Expression.AndAlso);

    public static Expression<Func<T, bool>> Or<T>(Expression<Func<T, bool>> left, Expression<Func<T, bool>> right) =>
        Join(left, right, Expression.OrElse);

    private static Expression<Func<T, bool>> Join<T>(
        Expression<Func<T, bool>> left,
        Expression<Func<T, bool>> right,
        Func<Expression, Expression, BinaryExpression> join)
    {
        ParameterExpression parameter = left.Parameters[0];
        Expression body = new Replace(right.Parameters[0], parameter).Visit(right.Body);

        return Expression.Lambda<Func<T, bool>>(join(left.Body, body), parameter);
    }

    private sealed class Replace(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : node;
    }
}
