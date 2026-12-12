// Поза класом подію можна тільки доповнювати й прибирати
Thermometer thermometer = new Thermometer();

thermometer.Changed = Journal.Write;
thermometer.Changed?.Invoke(100);
Action<int>? copy = thermometer.Changed;

class Thermometer
{
    public event Action<int>? Changed;

    public void Set(int degrees) => Changed?.Invoke(degrees);
}

static class Journal
{
    public static void Write(int degrees) => Console.WriteLine(degrees);
}
