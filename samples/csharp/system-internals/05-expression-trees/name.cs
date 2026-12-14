// Ім'я властивості з лямбди
#:property PublishAot=false
using System.Linq.Expressions;

Console.WriteLine(Name<User>(u => u.Email));
Console.WriteLine(Name<User>(u => u.Age));

try
{
    Name<User>(u => u.Age + 1);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

static string Name<T>(Expression<Func<T, object?>> selector)
{
    Expression body = selector.Body;

    if (body is UnaryExpression { NodeType: ExpressionType.Convert } convert)
    {
        body = convert.Operand;
    }

    return body is MemberExpression member
        ? member.Member.Name
        : throw new ArgumentException($"очікувалася властивість, а не {body.NodeType}");
}

record User(string Email, int Age);
