// Числовий літерал — це int, а не T
using System.Numerics;

Console.WriteLine(Next(1));
Console.WriteLine(Next("1"));

static T Next<T>(T value) where T : INumber<T>
{
    T zero = 0;
    return value + 1;
}
