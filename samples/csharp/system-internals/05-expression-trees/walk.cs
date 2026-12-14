// Рекурсивний обхід дерева
#:property PublishAot=false
using System.Linq.Expressions;

Expression<Func<int, int, int>> tree = (a, b) => (a + b) * Math.Abs(a - 10);
Print(tree.Body, 0);

static void Print(Expression node, int depth)
{
    string indent = new(' ', depth * 2);

    switch (node)
    {
        case BinaryExpression binary:
            Console.WriteLine($"{indent}{binary.NodeType}");
            Print(binary.Left, depth + 1);
            Print(binary.Right, depth + 1);
            break;
        case MethodCallExpression call:
            Console.WriteLine($"{indent}Call {call.Method.Name}");
            foreach (Expression argument in call.Arguments) Print(argument, depth + 1);
            break;
        case ConstantExpression constant:
            Console.WriteLine($"{indent}Constant {constant.Value}");
            break;
        case ParameterExpression parameter:
            Console.WriteLine($"{indent}Parameter {parameter.Name}");
            break;
        default:
            Console.WriteLine($"{indent}{node.NodeType}");
            break;
    }
}
