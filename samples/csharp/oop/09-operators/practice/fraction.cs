// Практичне завдання 1: дроби
Fraction half = new Fraction(1, 2);
Fraction third = new Fraction(1, 3);

Fraction sum = half + third;
Fraction product = half * third;
Console.WriteLine($"сума {sum.Describe()}, добуток {product.Describe()}");
Console.WriteLine($"2/4 == 1/2: {new Fraction(2, 4) == half}");
Console.WriteLine($"сума як double: {(double)sum:F4}");

class Fraction
{
    public int Numerator { get; }
    public int Denominator { get; }

    public Fraction(int numerator, int denominator)
    {
        ArgumentOutOfRangeException.ThrowIfZero(denominator);

        int divisor = Gcd(Math.Abs(numerator), Math.Abs(denominator));
        int sign = denominator < 0 ? -1 : 1;
        Numerator = sign * numerator / divisor;
        Denominator = sign * denominator / divisor;
    }

    public string Describe() => $"{Numerator}/{Denominator}";

    public static Fraction operator +(Fraction left, Fraction right) =>
        new Fraction(
            left.Numerator * right.Denominator + right.Numerator * left.Denominator,
            left.Denominator * right.Denominator);

    public static Fraction operator *(Fraction left, Fraction right) =>
        new Fraction(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

    public static bool operator ==(Fraction left, Fraction right) =>
        left.Numerator == right.Numerator && left.Denominator == right.Denominator;

    public static bool operator !=(Fraction left, Fraction right) => !(left == right);

    public static explicit operator double(Fraction fraction) =>
        (double)fraction.Numerator / fraction.Denominator;

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        return a;
    }
}
