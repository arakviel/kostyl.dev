// implicit працює без приведення, explicit — лише з ним
Celsius water = new Celsius(100);

double degrees = water;                        // Celsius -> double, implicit
Fahrenheit boiling = (Fahrenheit)water;        // Celsius -> Fahrenheit, explicit
Celsius body = (Celsius)36.6;                  // double -> Celsius, explicit

Console.WriteLine($"{degrees} C = {boiling.Degrees} F");
Console.WriteLine($"{body.Degrees} C");

try
{
    Celsius impossible = (Celsius)(-300.0);
    Console.WriteLine(impossible.Degrees);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відхилено: {ex.ActualValue}");
}

class Celsius
{
    public double Degrees { get; }

    public Celsius(double degrees) => Degrees = degrees;

    public static implicit operator double(Celsius celsius) => celsius.Degrees;

    public static explicit operator Celsius(double degrees)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degrees, -273.15);
        return new Celsius(degrees);
    }
}

class Fahrenheit
{
    public double Degrees { get; }

    public Fahrenheit(double degrees) => Degrees = degrees;

    public static explicit operator Fahrenheit(Celsius celsius) =>
        new Fahrenheit(celsius.Degrees * 9 / 5 + 32);
}
