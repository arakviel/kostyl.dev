// Оператори <, >, <= і >= для власного класу
Time start = new Time(9, 30);
Time end = new Time(10, 5);
Time deadline = new Time(10, 5);

Console.WriteLine($"start < end: {start < end}");
Console.WriteLine($"start > end: {start > end}");
Console.WriteLine($"end <= deadline: {end <= deadline}");
Console.WriteLine($"end >= deadline: {end >= deadline}");

class Time
{
    private readonly int _totalMinutes;

    public Time(int hours, int minutes) => _totalMinutes = hours * 60 + minutes;

    public static bool operator <(Time left, Time right) => left._totalMinutes < right._totalMinutes;

    public static bool operator >(Time left, Time right) => left._totalMinutes > right._totalMinutes;

    public static bool operator <=(Time left, Time right) => !(left > right);

    public static bool operator >=(Time left, Time right) => !(left < right);
}
