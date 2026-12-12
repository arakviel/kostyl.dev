// Власні дроби й звичайні int додаються одним методом
using System.Globalization;
using System.Numerics;

Console.WriteLine(SumAll<Fraction>("1/2;1/3;1/6"));
Console.WriteLine(SumAll<Fraction>("1/4;1/4"));
Console.WriteLine(SumAll<int>("1;2;3"));

static T SumAll<T>(string line)
    where T : IParsable<T>, IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
{
    T total = T.AdditiveIdentity;

    foreach (string part in line.Split(';'))
    {
        total += T.Parse(part, CultureInfo.InvariantCulture);
    }

    return total;
}

readonly record struct Fraction(int Numerator, int Denominator)
    : IParsable<Fraction>, IAdditionOperators<Fraction, Fraction, Fraction>, IAdditiveIdentity<Fraction, Fraction>
{
    public static Fraction AdditiveIdentity => new Fraction(0, 1);

    public static Fraction operator +(Fraction left, Fraction right)
    {
        int numerator = left.Numerator * right.Denominator + right.Numerator * left.Denominator;
        int denominator = left.Denominator * right.Denominator;
        int divisor = GreatestCommonDivisor(numerator, denominator);

        return new Fraction(numerator / divisor, denominator / divisor);
    }

    public static Fraction Parse(string text, IFormatProvider? provider)
    {
        if (TryParse(text, provider, out Fraction fraction))
        {
            return fraction;
        }

        throw new FormatException($"Не дріб: {text}");
    }

    public static bool TryParse(string? text, IFormatProvider? provider, out Fraction fraction)
    {
        fraction = default;
        string[] parts = (text ?? "").Split('/');

        if (parts.Length != 2
            || !int.TryParse(parts[0], provider, out int numerator)
            || !int.TryParse(parts[1], provider, out int denominator)
            || denominator == 0)
        {
            return false;
        }

        fraction = new Fraction(numerator, denominator);
        return true;
    }

    public override string ToString() => $"{Numerator}/{Denominator}";

    private static int GreatestCommonDivisor(int left, int right) =>
        right == 0 ? Math.Abs(left) : GreatestCommonDivisor(right, left % right);
}
