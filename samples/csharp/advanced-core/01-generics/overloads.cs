// Перевантаження обирає компілятор, а не runtime
Printer.Describe(5);
Printer.Describe("текст");
Printer.Describe<int>(5);
Printer.Forward(5);

static class Printer
{
    public static void Describe(int value) => Console.WriteLine($"Describe(int): {value}");

    public static void Describe<T>(T value) =>
        Console.WriteLine($"Describe<T>, T = {typeof(T).Name}: {value}");

    public static void Forward<T>(T value) => Describe(value);
}
