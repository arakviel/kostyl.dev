// Присвоєння та літерал кортежу в дерево не потрапляють
using System.Linq.Expressions;

Expression<Func<int, int>> assign = x => x = 5;
Expression<Func<(int, int)>> pair = () => (1, 2);

Console.WriteLine($"{assign} {pair}");
