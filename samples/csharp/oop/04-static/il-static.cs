// Як компілятор обробляє const, static readonly і static-поле
Console.WriteLine(Sample.Next());

class Sample
{
    public const int Limit = 3;
    public static readonly int Timeout = 30;
    private static int _counter;

    public static int Next()
    {
        _counter++;
        return _counter + Limit + Timeout;
    }
}

class WithoutStaticCtor
{
    public static int value = 5;
}

class WithStaticCtor
{
    public static int value;

    static WithStaticCtor()
    {
        value = 5;
    }
}
