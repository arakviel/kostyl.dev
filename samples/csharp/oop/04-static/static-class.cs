// Статичний клас: лише static-члени, об'єкти створювати не можна
Console.WriteLine($"100 C = {Temperature.ToFahrenheit(100)} F");
Console.WriteLine($"0 C = {Temperature.ToKelvin(0)} K");
Console.WriteLine($"-40 C = {Temperature.ToFahrenheit(-40)} F");

try
{
    Temperature.ToKelvin(-300);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.ParamName} = {ex.ActualValue}");
}

static class Temperature
{
    public static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;

    public static double ToKelvin(double celsius)
    {
        if (celsius < -273.15)
        {
            throw new ArgumentOutOfRangeException(nameof(celsius), celsius, "нижче абсолютного нуля");
        }
        return celsius + 273.15;
    }
}
