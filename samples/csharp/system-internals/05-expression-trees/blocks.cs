// Блок, змінні та цикл у дереві: сума від 1 до n
#:property PublishAot=false
using System.Linq.Expressions;

ParameterExpression n = Expression.Parameter(typeof(int), "n");
ParameterExpression sum = Expression.Variable(typeof(int), "sum");
ParameterExpression i = Expression.Variable(typeof(int), "i");
LabelTarget exit = Expression.Label(typeof(int));

Expression body = Expression.Block(
    [sum, i],
    Expression.Assign(sum, Expression.Constant(0)),
    Expression.Assign(i, Expression.Constant(1)),
    Expression.Loop(
        Expression.IfThenElse(
            Expression.LessThanOrEqual(i, n),
            Expression.Block(
                Expression.AddAssign(sum, i),
                Expression.PostIncrementAssign(i)),
            Expression.Break(exit, sum)),
        exit));

Func<int, int> total = Expression.Lambda<Func<int, int>>(body, n).Compile();
Console.WriteLine(total(100));
