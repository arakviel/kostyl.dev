// = виконується один раз під час створення об'єкта, => — під час кожного читання
Console.WriteLine("створення об'єкта:");
Probe probe = new Probe();

Console.WriteLine("читання Once:");
Console.WriteLine(probe.Once);
Console.WriteLine(probe.Once);

Console.WriteLine("читання Every:");
Console.WriteLine(probe.Every);
Console.WriteLine(probe.Every);

class Probe
{
    private static int _calls;

    public string Once { get; } = Next("Once");

    public string Every => Next("Every");

    private static string Next(string name)
    {
        _calls++;
        Console.WriteLine($"  виклик Next для {name}");
        return $"{name}: значення №{_calls}";
    }
}
