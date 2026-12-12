// Що доступно для T з обмеженням INumber<T>
using System.Numerics;

Report<int>([4, -9, 7]);
Report<decimal>([2.5m, -0.5m]);

static void Report<T>(T[] values) where T : INumber<T>
{
    T min = values[0];
    T max = values[0];

    foreach (T value in values)
    {
        min = T.Min(min, value);
        max = T.Max(max, value);
    }

    Console.WriteLine($"{typeof(T).Name}: від {min} до {max}, модуль мінімуму {T.Abs(min)}");
    Console.WriteLine($"  {max} ціле: {T.IsInteger(max)}, парне: {T.IsEvenInteger(max)}");
    Console.WriteLine($"  {max} у межах від 0 до 5: {T.Clamp(max, T.Zero, T.CreateChecked(5))}");
}
