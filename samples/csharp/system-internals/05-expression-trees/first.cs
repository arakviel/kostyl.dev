// Та сама лямбда як делегат і як дерево
#:property PublishAot=false
using System.Linq.Expressions;

Func<int, int> code = x => x * 2 + 1;
Expression<Func<int, int>> tree = x => x * 2 + 1;

Console.WriteLine(code);
Console.WriteLine(tree);
Console.WriteLine(code(5));

Func<int, int> compiled = tree.Compile();
Console.WriteLine(compiled(5));
