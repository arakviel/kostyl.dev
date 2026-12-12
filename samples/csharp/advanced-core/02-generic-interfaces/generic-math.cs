// Generic math: числові типи .NET реалізують інтерфейс INumber<T>
using System.Numerics;

Console.WriteLine(Sum<int>([1, 2, 3]));
Console.WriteLine(Sum<double>([0.1, 0.2]));
Console.WriteLine(Sum<decimal>([0.1m, 0.2m]));
Console.WriteLine(Sum<BigInteger>([BigInteger.Pow(10, 20), 1]));

static T Sum<T>(T[] values) where T : INumber<T>
{
    T total = T.Zero;

    foreach (T value in values)
    {
        total += value;
    }

    return total;
}
