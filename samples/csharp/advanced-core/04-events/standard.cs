// Стандартний шаблон: відправник, аргументи події та метод On...
Thermometer kitchen = new Thermometer("кухня");
Thermometer street = new Thermometer("вулиця");

kitchen.Changed += Screen.Show;
street.Changed += Screen.Show;

kitchen.Set(22);
street.Set(-3);
kitchen.Set(22); // значення не змінилося
kitchen.Set(25);

class TemperatureChangedEventArgs : EventArgs
{
    public TemperatureChangedEventArgs(int previous, int current)
    {
        Previous = previous;
        Current = current;
    }

    public int Previous { get; }

    public int Current { get; }
}

class Thermometer
{
    private int _degrees;

    public Thermometer(string room) => Room = room;

    public string Room { get; }

    public event EventHandler<TemperatureChangedEventArgs>? Changed;

    public void Set(int degrees)
    {
        if (degrees == _degrees)
        {
            return;
        }

        int previous = _degrees;
        _degrees = degrees;
        OnChanged(new TemperatureChangedEventArgs(previous, degrees));
    }

    protected virtual void OnChanged(TemperatureChangedEventArgs e) => Changed?.Invoke(this, e);
}

static class Screen
{
    public static void Show(object? sender, TemperatureChangedEventArgs e)
    {
        if (sender is Thermometer thermometer)
        {
            Console.WriteLine($"{thermometer.Room}: {e.Previous} -> {e.Current}");
        }
    }
}
