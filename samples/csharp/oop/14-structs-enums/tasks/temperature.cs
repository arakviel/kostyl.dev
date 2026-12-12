// Незмінна структура з природним порядком
Temperature[] week = [new(21.5), new(-5), new(0), new(36.6)];

Array.Sort(week);

foreach (Temperature temperature in week)
{
    Console.WriteLine(temperature);
}

readonly struct Temperature : IComparable<Temperature>
{
    public double Celsius { get; }

    public Temperature(double celsius) => Celsius = celsius;

    public double Fahrenheit => Celsius * 9 / 5 + 32;

    public int CompareTo(Temperature other) => Celsius.CompareTo(other.Celsius);

    public override string ToString() => $"{Celsius:F1} °C = {Fahrenheit:F1} °F";
}
