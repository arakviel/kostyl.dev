// Dispose як відписка від події
Thermometer thermometer = new();

using (new Display(thermometer, "екран"))
{
    thermometer.Set(20);
    thermometer.Set(21);
}

thermometer.Set(22);
Console.WriteLine($"обробників: {thermometer.HandlerCount}");

class Thermometer
{
    public event Action<int>? Changed;

    public int HandlerCount => Changed?.GetInvocationList().Length ?? 0;

    public void Set(int value) => Changed?.Invoke(value);
}

sealed class Display : IDisposable
{
    private readonly Thermometer _source;
    private readonly string _name;

    public Display(Thermometer source, string name)
    {
        _source = source;
        _name = name;
        _source.Changed += Show;
    }

    private void Show(int value) => Console.WriteLine($"{_name}: {value}°");

    public void Dispose() => _source.Changed -= Show;
}
