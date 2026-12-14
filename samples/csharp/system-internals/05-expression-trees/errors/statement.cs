// Лямбду з блоком компілятор у дерево не перетворює
using System.Linq.Expressions;

Expression<Func<int, int>> tree = x =>
{
    return x + 1;
};

Console.WriteLine(tree);
