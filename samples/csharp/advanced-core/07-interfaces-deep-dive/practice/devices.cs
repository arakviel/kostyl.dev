// Рівень 1. Пристрої зі спільною поведінкою
IDevice[] devices = [new Lamp(), new Heater()];

foreach (IDevice device in devices)
{
    device.Restart();
}

interface IDevice
{
    string Name { get; }

    void TurnOn() => Console.WriteLine($"{Name}: увімкнено");

    void TurnOff() => Console.WriteLine($"{Name}: вимкнено");

    void Restart()
    {
        TurnOff();
        TurnOn();
    }
}

class Lamp : IDevice
{
    public string Name => "лампа";
}

class Heater : IDevice
{
    public string Name => "обігрівач";

    public void TurnOn() => Console.WriteLine($"{Name}: прогрівання 30 с");
}
