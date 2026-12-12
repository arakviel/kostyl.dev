ISwitchable[] devices = [new Lamp(), new Fan()];

foreach (ISwitchable device in devices)
{
    device.Toggle();
    Console.WriteLine($"{device.Name}: {(device.IsOn ? "увімкнено" : "вимкнено")}");
}

devices[0].Toggle();
Console.WriteLine($"{devices[0].Name}: {(devices[0].IsOn ? "увімкнено" : "вимкнено")}");

interface ISwitchable
{
    string Name { get; }

    bool IsOn { get; }

    void Toggle();
}

class Lamp : ISwitchable
{
    public string Name => "лампа";

    public bool IsOn { get; private set; }

    public void Toggle() => IsOn = !IsOn;
}

class Fan : ISwitchable
{
    public string Name => "вентилятор";

    public bool IsOn { get; private set; }

    public void Toggle() => IsOn = !IsOn;
}
