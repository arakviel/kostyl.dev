// Перевантажені Deconstruct відрізняються кількістю параметрів
Time time = new Time(2, 5, 40);

var (hours, minutes) = time;
Console.WriteLine($"{hours} год {minutes} хв");

var (h, m, s) = time;
Console.WriteLine($"{h} год {m} хв {s} с");

class Time
{
    public int Hours { get; }
    public int Minutes { get; }
    public int Seconds { get; }

    public Time(int hours, int minutes, int seconds)
    {
        Hours = hours;
        Minutes = minutes;
        Seconds = seconds;
    }

    public void Deconstruct(out int hours, out int minutes)
    {
        hours = Hours;
        minutes = Minutes;
    }

    public void Deconstruct(out int hours, out int minutes, out int seconds)
    {
        hours = Hours;
        minutes = Minutes;
        seconds = Seconds;
    }
}
