// Розв'язок «Спробуйте: дві шкали температури»
Temperature temperature = new Temperature();
temperature.Celsius = 100;
Console.WriteLine($"{temperature.Celsius} C = {temperature.Fahrenheit} F");

temperature.Fahrenheit = 32;
Console.WriteLine($"{temperature.Celsius} C = {temperature.Fahrenheit} F");

class Temperature
{
    public double Celsius { get; set; }

    public double Fahrenheit
    {
        get => Celsius * 9 / 5 + 32;
        set => Celsius = (value - 32) * 5 / 9;
    }
}
