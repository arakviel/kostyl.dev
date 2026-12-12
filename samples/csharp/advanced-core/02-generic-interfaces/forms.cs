// Усі види статичних членів інтерфейсу та обидва способи реалізації
Show<Meter>();
Show<Foot>();

static void Show<T>() where T : IUnit<T>
{
    T one = T.Parse("3");
    T sum = one + one;
    Console.WriteLine($"{T.Symbol}: {sum.Value} ({T.Describe()})");
}

interface IUnit<TSelf> where TSelf : IUnit<TSelf>
{
    static abstract string Symbol { get; }

    static abstract TSelf Parse(string text);

    static abstract TSelf operator +(TSelf left, TSelf right);

    static virtual string Describe() => "одиниця довжини";

    double Value { get; }
}

readonly record struct Meter(double Value) : IUnit<Meter>
{
    public static string Symbol => "м";

    public static Meter Parse(string text) => new Meter(double.Parse(text));

    public static Meter operator +(Meter left, Meter right) => new Meter(left.Value + right.Value);
}

readonly record struct Foot(double Value) : IUnit<Foot>
{
    static string IUnit<Foot>.Symbol => "фут";

    public static Foot Parse(string text) => new Foot(double.Parse(text));

    public static Foot operator +(Foot left, Foot right) => new Foot(left.Value + right.Value);

    public static string Describe() => "0.3048 м";
}
