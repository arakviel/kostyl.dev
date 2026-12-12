// Переповнення в узагальненому коді виявляє лише checked, як і зі звичайним int
using System.Numerics;

Console.WriteLine(Add(int.MaxValue, 1));

try
{
    Console.WriteLine(AddChecked(int.MaxValue, 1));
}
catch (OverflowException)
{
    Console.WriteLine("переповнення");
}

static T Add<T>(T left, T right) where T : INumber<T> => left + right;

static T AddChecked<T>(T left, T right) where T : INumber<T> => checked(left + right);
