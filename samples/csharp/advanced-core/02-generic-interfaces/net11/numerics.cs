// .NET 11: випадкові числа будь-якого цілого типу й узагальнений Complex<T>
using System.Numerics;

Random random = new Random(42);
Console.WriteLine(Dice<int>(random));
Console.WriteLine(Dice<byte>(random));
Console.WriteLine(Dice<long>(random));

Complex<float> a = new(1, 2);
Complex<float> b = new(3, 4);
Console.WriteLine(a * b);
Console.WriteLine(Square(a));
Console.WriteLine(Square(3));

static T Dice<T>(Random random) where T : IBinaryInteger<T>, IMinMaxValue<T> =>
    random.NextInteger(T.One, T.CreateChecked(7));

static T Square<T>(T value) where T : IMultiplyOperators<T, T, T> => value * value;
