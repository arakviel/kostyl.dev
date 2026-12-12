// Розумний дім: вмикання спільне для всіх, яскравість — лише там, де вона є
List<ISwitchable> home = [new Lamp("коридор"), new DimmableLamp("вітальня"), new Kettle()];

foreach (ISwitchable device in home)
{
    device.TurnOn();

    if (device is IDimmable dimmable)
    {
        dimmable.Level = 30;
    }
}

Print();

foreach (ISwitchable device in home)
{
    device.TurnOff();
}

Print();

void Print()
{
    foreach (ISwitchable device in home)
    {
        Console.WriteLine(device);
    }

    Console.WriteLine("--");
}

interface ISwitchable
{
    bool IsOn { get; }

    void TurnOn();

    void TurnOff();
}

interface IDimmable : ISwitchable
{
    int Level { get; set; }
}

class Lamp : ISwitchable
{
    private readonly string _room;

    public Lamp(string room) => _room = room;

    public bool IsOn { get; private set; }

    public void TurnOn() => IsOn = true;

    public void TurnOff() => IsOn = false;

    public override string ToString() => $"лампа ({_room}): {(IsOn ? "увімкнено" : "вимкнено")}";
}

class DimmableLamp : Lamp, IDimmable
{
    public DimmableLamp(string room) : base(room) { }

    public int Level { get; set; } = 100;

    public override string ToString() => $"{base.ToString()}, яскравість {Level}%";
}

class Kettle : ISwitchable
{
    public bool IsOn { get; private set; }

    public void TurnOn() => IsOn = true;

    public void TurnOff() => IsOn = false;

    public override string ToString() => $"чайник: {(IsOn ? "гріє" : "вимкнений")}";
}
