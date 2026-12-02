// Розв'язок «Спробуйте: статичний метод»
Console.WriteLine($"0 C = {Temperature.ToFahrenheit(0)} F");
Console.WriteLine($"36.6 C = {Temperature.ToFahrenheit(36.6):F1} F");
Console.WriteLine($"100 C = {Temperature.ToFahrenheit(100)} F");
Console.WriteLine($"212 F = {Temperature.ToCelsius(212)} C");
Console.WriteLine($"-40 F = {Temperature.ToCelsius(-40)} C");

class Temperature
{
    public static double ToFahrenheit(double celsius)
    {
        return celsius * 9 / 5 + 32;
    }

    public static double ToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 5 / 9;
    }
}
