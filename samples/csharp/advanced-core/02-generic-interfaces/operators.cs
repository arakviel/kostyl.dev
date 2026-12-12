// Оператор у контракті інтерфейсу: один метод Sum для різних власних типів
Money[] payments = [new Money(100.50m), new Money(200m)];
Duration[] lessons = [new Duration(80), new Duration(55)];

Console.WriteLine(Sum(payments));
Console.WriteLine(Sum(lessons));

static T Sum<T>(T[] values) where T : IAddable<T>
{
    T total = T.Zero;

    foreach (T value in values)
    {
        total += value;
    }

    return total;
}

interface IAddable<TSelf> where TSelf : IAddable<TSelf>
{
    static abstract TSelf Zero { get; }

    static abstract TSelf operator +(TSelf left, TSelf right);
}

readonly record struct Money(decimal Amount) : IAddable<Money>
{
    public static Money Zero => new Money(0);

    public static Money operator +(Money left, Money right) => new Money(left.Amount + right.Amount);

    public override string ToString() => $"{Amount:F2} грн";
}

readonly record struct Duration(int Minutes) : IAddable<Duration>
{
    public static Duration Zero => new Duration(0);

    public static Duration operator +(Duration left, Duration right) =>
        new Duration(left.Minutes + right.Minutes);

    public override string ToString() => $"{Minutes / 60} год {Minutes % 60} хв";
}
