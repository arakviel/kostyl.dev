// З кількох результатів делегат повертає лише останній
Source source = Numbers.One;
source += Numbers.Two;

Console.WriteLine($"виклик делегата: {source()}");

foreach (Source single in Delegate.EnumerateInvocationList(source))
{
    Console.WriteLine($"окремо: {single()}");
}

delegate int Source();

static class Numbers
{
    public static int One() => 1;

    public static int Two() => 2;
}
