// Розв'язок «Спробуйте: тривалість»
Duration duration = new Duration(5025);

var (hours, minutes, seconds) = duration;
Console.WriteLine($"{hours}:{minutes:D2}:{seconds:D2}");

var (totalMinutes, rest) = duration;
Console.WriteLine($"{totalMinutes} хв {rest} с");

class Duration
{
    public int TotalSeconds { get; }

    public Duration(int totalSeconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalSeconds);
        TotalSeconds = totalSeconds;
    }

    public void Deconstruct(out int hours, out int minutes, out int seconds)
    {
        hours = TotalSeconds / 3600;
        minutes = TotalSeconds % 3600 / 60;
        seconds = TotalSeconds % 60;
    }

    public void Deconstruct(out int minutes, out int seconds)
    {
        minutes = TotalSeconds / 60;
        seconds = TotalSeconds % 60;
    }
}
