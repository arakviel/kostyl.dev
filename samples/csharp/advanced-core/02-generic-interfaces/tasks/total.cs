// Сума чисел, записаних у рядку через крапку з комою
using System.Globalization;
using System.Numerics;

Console.WriteLine(Total<int>("3;4;5"));
Console.WriteLine(Total<decimal>("0.5;0.25").ToString(CultureInfo.InvariantCulture));

static T Total<T>(string line) where T : INumber<T>
{
    T total = T.Zero;

    foreach (string part in line.Split(';'))
    {
        total += T.Parse(part, CultureInfo.InvariantCulture);
    }

    return total;
}
