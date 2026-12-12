// Практичне завдання 4: partial-конструктор і перевірка
Temperature temperature = new Temperature(100);
var (celsius, fahrenheit) = temperature;
Console.WriteLine($"{celsius} C = {fahrenheit} F");

try
{
    Temperature impossible = new Temperature(-300);
    Console.WriteLine(impossible.Celsius);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відхилено: {ex.ActualValue}");
}

partial class Temperature
{
    public double Celsius { get; }

    public partial Temperature(double celsius);

    public void Deconstruct(out double celsius, out double fahrenheit) =>
        (celsius, fahrenheit) = (Celsius, Celsius * 9 / 5 + 32);
}

partial class Temperature
{
    public partial Temperature(double celsius)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(celsius, -273.15);
        Celsius = celsius;
    }
}
