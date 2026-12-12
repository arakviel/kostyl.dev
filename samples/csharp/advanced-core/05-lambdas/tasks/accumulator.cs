// Функція, яка пам'ятає суму
Func<int, int> first = Make.Accumulator();
Func<int, int> second = Make.Accumulator();

Console.WriteLine(first(5));
Console.WriteLine(first(10));
Console.WriteLine(second(1));
Console.WriteLine(first(-3));

static class Make
{
    public static Func<int, int> Accumulator()
    {
        int sum = 0;

        return value =>
        {
            sum += value;
            return sum;
        };
    }
}
