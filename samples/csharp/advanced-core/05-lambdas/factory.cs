// Захоплена змінна живе, доки живий делегат
Func<int> first = Factory.Counter();
Func<int> second = Factory.Counter();

Console.WriteLine($"{first()} {first()} {first()}");
Console.WriteLine(second());

Func<int, int> triple = Factory.MultiplyBy(3);
Func<int, int> tenfold = Factory.MultiplyBy(10);

Console.WriteLine($"{triple(14)} {tenfold(14)}");

static class Factory
{
    public static Func<int> Counter()
    {
        int count = 0;
        return () => ++count;
    }

    public static Func<int, int> MultiplyBy(int factor) => number => number * factor;
}
