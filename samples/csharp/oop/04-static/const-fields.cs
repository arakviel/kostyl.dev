// const: значення відоме під час компіляції, поле неявно static
Console.WriteLine($"25 C = {Temperature.ToKelvin(25)} {Temperature.Unit}");
Console.WriteLine($"-300 C = {Temperature.ToKelvin(-300)} {Temperature.Unit}");

static class Temperature
{
    public const double AbsoluteZero = -273.15;
    public const string Unit = "K";

    public static double ToKelvin(double celsius)
    {
        const int Decimals = 2;                    // локальна константа
        if (celsius < AbsoluteZero)
        {
            return double.NaN;
        }
        return Math.Round(celsius - AbsoluteZero, Decimals);
    }
}
