// Практичне завдання 3: static-клас і using static
using static Units.Length;
using static Units.Weight;

Console.WriteLine($"5 миль = {MilesToKm(5):F3} км");
Console.WriteLine($"10 фунтів = {PoundsToKg(10):F3} кг");

namespace Units
{
    static class Length
    {
        public const double KmInMile = 1.609344;

        public static double MilesToKm(double miles) => miles * KmInMile;
    }

    static class Weight
    {
        public const double KgInPound = 0.45359237;

        public static double PoundsToKg(double pounds) => pounds * KgInPound;
    }
}
