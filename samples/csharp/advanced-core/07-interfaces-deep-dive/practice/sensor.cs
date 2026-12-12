// Рівень 3. Дві системи виміру та точка розширення для нащадків
Sensor[] sensors = [new Sensor(10), new CalibratedSensor(10, 1)];

foreach (Sensor sensor in sensors)
{
    IMetric metric = sensor;
    IImperial imperial = sensor;

    Console.WriteLine($"{metric.Value} м = {imperial.Value} фт");
}

interface IMetric
{
    int Value { get; }
}

interface IImperial
{
    int Value { get; }
}

class Sensor : IMetric, IImperial
{
    private readonly int _meters;

    public Sensor(int meters) => _meters = meters;

    int IMetric.Value => Read();

    int IImperial.Value => Read() * 328 / 100;

    protected virtual int Read() => _meters;
}

class CalibratedSensor : Sensor
{
    private readonly int _offset;

    public CalibratedSensor(int meters, int offset)
        : base(meters) => _offset = offset;

    protected override int Read() => base.Read() + _offset;
}
