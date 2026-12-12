// Подія: ззовні можна лише підписатися й відписатися
Thermometer thermometer = new Thermometer();
Alarm alarm = new Alarm(30);

thermometer.Changed += Screen.Show;
thermometer.Changed += alarm.Check;

thermometer.Set(21);
thermometer.Set(35);

thermometer.Changed -= Screen.Show;
thermometer.Set(40);

class Thermometer
{
    public event Action<int>? Changed;

    public void Set(int degrees) => Changed?.Invoke(degrees);
}

static class Screen
{
    public static void Show(int degrees) => Console.WriteLine($"екран: {degrees}");
}

class Alarm
{
    private readonly int _limit;

    public Alarm(int limit) => _limit = limit;

    public void Check(int degrees)
    {
        if (degrees > _limit)
        {
            Console.WriteLine($"тривога: {degrees} вище за {_limit}");
        }
    }
}
