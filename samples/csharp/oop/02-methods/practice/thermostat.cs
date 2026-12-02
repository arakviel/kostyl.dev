// Практичне завдання 4: рефакторинг класу з public-полями в клас з інваріантами
Thermostat room = new Thermostat();
room.SetTarget(21);
Console.WriteLine(room.Describe());

room.SetTarget(40);
Console.WriteLine(room.Describe());

room.SetTarget(5);
Console.WriteLine(room.Describe());

room.SetMode("eco");
Console.WriteLine(room.Describe());

try
{
    room.SetMode("turbo");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"відмова: {ex.Message}");
}

class Thermostat
{
    private int _target = 20;
    private string _mode = "auto";

    public void SetTarget(int value)
    {
        _target = Math.Clamp(value, 10, 30);        // значення за межами діапазону обрізається
    }

    public void SetMode(string mode)
    {
        if (mode != "auto" && mode != "eco" && mode != "off")
        {
            throw new ArgumentException($"невідомий режим '{mode}'");
        }
        _mode = mode;
    }

    public string Describe() => $"режим {_mode}, ціль {_target} C";
}
