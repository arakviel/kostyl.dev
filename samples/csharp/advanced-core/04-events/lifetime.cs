// Видавець тримає підписника, доки той не відпишеться
Station station = new Station();

Panel main = new Panel("головна", station);
Panel? temporary = new Panel("тимчасова", station);

temporary = null; // змінної більше немає, а підписка є
station.Measure(1);

main.Close();
station.Measure(2);

Console.WriteLine($"підписників: {station.Subscribers}");

class Station
{
    public event Action<int>? Measured;

    public int Subscribers => Measured?.GetInvocationList().Length ?? 0;

    public void Measure(int value) => Measured?.Invoke(value);
}

class Panel
{
    private readonly string _name;
    private readonly Station _station;

    public Panel(string name, Station station)
    {
        _name = name;
        _station = station;
        _station.Measured += Show;
    }

    public void Close() => _station.Measured -= Show;

    private void Show(int value) => Console.WriteLine($"{_name}: {value}");
}
