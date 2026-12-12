// Власні індексатори з параметрами типу Index і Range
Week week = new Week();

Console.WriteLine(week[^1]);
Console.WriteLine(string.Join(", ", week[1..3]));
Console.WriteLine(string.Join(", ", week[^2..]));

class Week
{
    private readonly string[] _days = ["пн", "вт", "ср", "чт", "пт"];

    public string this[Index day] => _days[day];

    public string[] this[Range days] => _days[days];
}
