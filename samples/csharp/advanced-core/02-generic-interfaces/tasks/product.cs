// Добуток елементів для будь-яких чисел
using System.Numerics;

Console.WriteLine(Product<int>([2, 3, 4]));
Console.WriteLine(Product<decimal>([0.5m, 8m]));
Console.WriteLine(Product<BigInteger>([10_000_000_000, 10_000_000_000]));
Console.WriteLine(Product<int>([]));

static T Product<T>(T[] values) where T : INumber<T>
{
    T result = T.One;

    foreach (T value in values)
    {
        result *= value;
    }

    return result;
}
