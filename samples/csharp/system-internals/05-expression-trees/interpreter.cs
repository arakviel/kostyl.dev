// Compile генерує IL, а там, де це неможливо, інтерпретує дерево
#:property PublishAot=false
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

Expression<Func<int, int>> tree = x => x * 2 + 1;

Console.WriteLine($"генерація коду доступна: {RuntimeFeature.IsDynamicCodeSupported}");
Console.WriteLine($"{tree.Compile()(5)} {tree.Compile(preferInterpretation: true)(5)}");
