// C# 14: partial-подія — оголошення в одній частині, реалізація в іншій
Sensor sensor = new Sensor();
sensor.Changed += Log.Write;
sensor.Raise();

partial class Sensor
{
    public partial event EventHandler? Changed;

    public void Raise() => OnChanged();
}

partial class Sensor
{
    private EventHandler? _changed;

    public partial event EventHandler? Changed
    {
        add
        {
            Console.WriteLine("підписка");
            _changed += value;
        }
        remove => _changed -= value;
    }

    private void OnChanged() => _changed?.Invoke(this, EventArgs.Empty);
}

static class Log
{
    public static void Write(object? sender, EventArgs e) => Console.WriteLine("значення змінилося");
}
