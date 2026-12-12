// Ділення в типі T для цілих чисел відкидає дробову частину
using System.Numerics;

int[] grades = [90, 85, 88];

Console.WriteLine(AverageInT(grades));
Console.WriteLine($"{Average(grades):F2}");

static T AverageInT<T>(T[] values) where T : INumber<T> => Sum(values) / T.CreateChecked(values.Length);

static double Average<T>(T[] values) where T : INumber<T> => double.CreateChecked(Sum(values)) / values.Length;

static T Sum<T>(T[] values) where T : INumber<T>
{
    T total = T.Zero;

    foreach (T value in values)
    {
        total += value;
    }

    return total;
}
