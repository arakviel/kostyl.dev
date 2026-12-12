// Найменше, найбільше й середнє значення для будь-яких чисел
using System.Numerics;

var grades = Describe<int>([90, 75, 88, 100]);
Console.WriteLine($"{grades.Min} {grades.Max} {grades.Average:F2}");

var prices = Describe<decimal>([19.99m, 5.50m, 12m]);
Console.WriteLine($"{prices.Min} {prices.Max} {prices.Average:F2}");

static (T Min, T Max, double Average) Describe<T>(T[] values) where T : INumber<T>
{
    T min = values[0];
    T max = values[0];
    T total = T.Zero;

    foreach (T value in values)
    {
        min = T.Min(min, value);
        max = T.Max(max, value);
        total += value;
    }

    return (min, max, double.CreateChecked(total) / values.Length);
}
