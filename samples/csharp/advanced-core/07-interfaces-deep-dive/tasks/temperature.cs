// Дві шкали з однаковим іменем властивості
Temperature water = new Temperature(100);
ICelsius celsius = water;
IFahrenheit fahrenheit = water;

Console.WriteLine($"{celsius.Degrees} °C");
Console.WriteLine($"{fahrenheit.Degrees} °F");

interface ICelsius
{
    double Degrees { get; }
}

interface IFahrenheit
{
    double Degrees { get; }
}

class Temperature : ICelsius, IFahrenheit
{
    private readonly double _celsius;

    public Temperature(double celsius) => _celsius = celsius;

    double ICelsius.Degrees => _celsius;

    double IFahrenheit.Degrees => _celsius * 9 / 5 + 32;
}
