// Та сама лямбда як дані, а не як код
using System.Linq.Expressions;

Expression<Func<int, bool>> rule = number => number > 5;

Console.WriteLine(rule);
Console.WriteLine(rule.Body);
Console.WriteLine(rule.Body.NodeType);

Func<int, bool> compiled = rule.Compile();
Console.WriteLine(compiled(7));
