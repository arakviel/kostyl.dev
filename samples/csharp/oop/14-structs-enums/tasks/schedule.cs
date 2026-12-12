// Дні занять як набір прапорців
Days schedule = Days.Monday | Days.Wednesday;
Console.WriteLine(schedule);

schedule |= Days.Friday;
schedule &= ~Days.Monday;
Console.WriteLine(schedule);

foreach (Days day in Enum.GetValues<Days>())
{
    if (day != Days.None)
    {
        Console.WriteLine($"{day}: {(schedule.HasFlag(day) ? "заняття" : "вільно")}");
    }
}

[Flags]
enum Days
{
    None = 0,
    Monday = 1 << 0,
    Tuesday = 1 << 1,
    Wednesday = 1 << 2,
    Thursday = 1 << 3,
    Friday = 1 << 4
}
