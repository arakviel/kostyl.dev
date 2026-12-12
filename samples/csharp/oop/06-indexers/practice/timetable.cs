// Практичне завдання 2: розклад «день і пара»
Timetable timetable = new Timetable();
timetable[0, 1] = "Алгоритми";
timetable[2, 3] = "Бази даних";

Console.WriteLine($"пн, 1 пара: {timetable[0, 1]}");
Console.WriteLine($"ср, 3 пара: {timetable[2, 3]}");
Console.WriteLine($"пт, 2 пара: {timetable[4, 2]}");

try
{
    timetable[5, 1] = "Фізика";
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"помилка: {ex.ParamName} = {ex.ActualValue}");
}

class Timetable
{
    public const int Days = 5;
    public const int Pairs = 4;

    private readonly string[,] _lessons = new string[Days, Pairs];

    public string this[int day, int pair]
    {
        get
        {
            Check(day, pair);
            return _lessons[day, pair - 1] ?? "вікно";
        }
        set
        {
            Check(day, pair);
            _lessons[day, pair - 1] = value;
        }
    }

    private static void Check(int day, int pair)
    {
        if (day < 0 || day >= Days)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, "день від 0 до 4");
        }
        if (pair < 1 || pair > Pairs)
        {
            throw new ArgumentOutOfRangeException(nameof(pair), pair, "пара від 1 до 4");
        }
    }
}
