// З чого складається дерево
#:property PublishAot=false
using System.Linq.Expressions;

Expression<Func<int, bool>> adult = age => age >= 18 && age < 65;

Console.WriteLine($"вузол: {adult.NodeType}");
Console.WriteLine($"параметр: {adult.Parameters[0].Name} ({adult.Parameters[0].Type.Name})");

var and = (BinaryExpression)adult.Body;
Console.WriteLine($"тіло: {and.NodeType}");
Console.WriteLine($"ліворуч: {and.Left}");
Console.WriteLine($"праворуч: {and.Right}");

var comparison = (BinaryExpression)and.Left;
Console.WriteLine($"{comparison.Left.NodeType}, {comparison.NodeType}, {comparison.Right.NodeType}");
