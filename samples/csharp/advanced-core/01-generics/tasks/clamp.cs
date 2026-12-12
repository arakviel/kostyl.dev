Console.WriteLine(Clamp(15, 0, 10));
Console.WriteLine(Clamp(-3, 0, 10));
Console.WriteLine(Clamp('я', 'а', 'д'));
Console.WriteLine(Clamp(new DateOnly(2027, 3, 1), new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)).Month);

static T Clamp<T>(T value, T min, T max) where T : IComparable<T>
{
    if (value.CompareTo(min) < 0)
    {
        return min;
    }

    return value.CompareTo(max) > 0 ? max : value;
}
