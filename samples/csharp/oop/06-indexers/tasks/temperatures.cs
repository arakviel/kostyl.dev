// Розв'язок «Спробуйте: температура за тиждень»
WeekTemperature week = new WeekTemperature();
week[0] = 18.5;
week[1] = 21;
week[6] = 25.5;

Console.WriteLine($"понеділок: {week[0]}, неділя: {week[6]}");
Console.WriteLine($"середа: {week[2]}");

try
{
    week[7] = 20;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"дня {ex.ActualValue} немає");
}

class WeekTemperature
{
    private readonly double[] _values = new double[7];

    public double this[int day]
    {
        get
        {
            Check(day);
            return _values[day];
        }
        set
        {
            Check(day);
            _values[day] = value;
        }
    }

    private void Check(int day)
    {
        if (day < 0 || day >= _values.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, "номер дня від 0 до 6");
        }
    }
}
