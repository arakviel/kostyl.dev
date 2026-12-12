// Такий інтерфейс може бути типом змінної, але не аргументом типу
IUnit one = new Meter();
List<IUnit> units = [one];

interface IUnit
{
    static abstract string Symbol { get; }
}

class Meter : IUnit
{
    public static string Symbol => "м";
}
