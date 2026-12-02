// Практичне завдання 1: дріб зі статичним фабричним методом і приватними помічниками
Fraction half = Fraction.Create(1, 2);
Fraction third = Fraction.Create(1, 3);
Fraction sum = half.Add(third);
Console.WriteLine($"{half.ToText()} + {third.ToText()} = {sum.ToText()}");

Fraction raw = Fraction.Create(6, 8);
Console.WriteLine($"до спрощення: {raw.ToText()}");
raw.Simplify();
Console.WriteLine($"після Simplify: {raw.ToText()}");

Fraction negative = Fraction.Create(3, -6);
Console.WriteLine($"3 / -6 = {negative.ToText()}");

try
{
    Fraction.Create(1, 0);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"помилка: {ex.Message}");
}

class Fraction
{
    private int _numerator;
    private int _denominator = 1;

    public static Fraction Create(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException("знаменник не може бути нулем", nameof(denominator));
        }
        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }
        Fraction result = new Fraction();
        result._numerator = numerator;
        result._denominator = denominator;
        return result;
    }

    public Fraction Add(Fraction other)
    {
        Fraction sum = Create(
            _numerator * other._denominator + other._numerator * _denominator,
            _denominator * other._denominator);
        sum.Simplify();
        return sum;
    }

    public void Simplify()
    {
        int divisor = Gcd(Math.Abs(_numerator), _denominator);
        _numerator /= divisor;
        _denominator /= divisor;
    }

    public string ToText() => $"{_numerator}/{_denominator}";

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        return a == 0 ? 1 : a;
    }
}
