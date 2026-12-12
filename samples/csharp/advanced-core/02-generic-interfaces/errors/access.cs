// Статичні члени інтерфейсу викликають лише через параметр типу
Meter meter = new Meter();
Console.WriteLine(IUnit.Symbol);
Console.WriteLine(meter.Symbol);
Console.WriteLine(Meter.Describe());

interface IUnit
{
    static abstract string Symbol { get; }

    static virtual string Describe() => "одиниця довжини";
}

class Meter : IUnit
{
    public static string Symbol => "м";
}
