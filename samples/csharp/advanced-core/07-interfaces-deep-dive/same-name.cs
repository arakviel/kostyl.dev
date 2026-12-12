// Однакові імена з різними типами результату: одна реалізація явна
Sensor sensor = new Sensor();
INumberSource number = sensor;
ITextSource text = sensor;

Console.WriteLine(number.Value + 1);
Console.WriteLine(text.Value);
Console.WriteLine(sensor.Value);

interface INumberSource
{
    int Value { get; }
}

interface ITextSource
{
    string Value { get; }
}

class Sensor : INumberSource, ITextSource
{
    public int Value => 21;

    string ITextSource.Value => $"{Value} °C";
}
