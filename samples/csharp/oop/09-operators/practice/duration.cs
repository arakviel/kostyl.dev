// Практичне завдання 2: тривалість у хвилинах
Duration lesson = 80;
Duration pause = 10;

Duration total = lesson + pause + lesson;
Duration rest = total - lesson;

Console.WriteLine($"разом: {total.Describe()}");
Console.WriteLine($"залишок: {rest.Describe()}");
Console.WriteLine($"пара довша за перерву: {lesson > pause}");

try
{
    Duration wrong = pause - lesson;
    Console.WriteLine(wrong.Describe());
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"від'ємна тривалість: {ex.ActualValue}");
}

class Duration
{
    public int Minutes { get; }

    public Duration(int minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minutes);
        Minutes = minutes;
    }

    public string Describe() => $"{Minutes / 60} год {Minutes % 60} хв";

    public static implicit operator Duration(int minutes) => new Duration(minutes);

    public static Duration operator +(Duration left, Duration right) =>
        new Duration(left.Minutes + right.Minutes);

    public static Duration operator -(Duration left, Duration right) =>
        new Duration(left.Minutes - right.Minutes);

    public static bool operator <(Duration left, Duration right) => left.Minutes < right.Minutes;

    public static bool operator >(Duration left, Duration right) => left.Minutes > right.Minutes;
}
