// Готові делегати бібліотеки: Action, Func, Predicate, Comparison, Converter
Action hello = Say.Hello;
Action<string, int> repeat = Say.Repeat;
Func<int> answer = Say.Answer;
Func<string, int> parse = int.Parse;
Func<int, int, int> max = Math.Max;
Predicate<string> empty = string.IsNullOrEmpty;
Comparison<string> order = string.CompareOrdinal;
Converter<int, string> money = Say.Money;

hello();
repeat("ха", 3);
Console.WriteLine(answer() + parse("8"));
Console.WriteLine(max(7, 11));
Console.WriteLine(empty(""));
Console.WriteLine(order("а", "б") < 0);
Console.WriteLine(money(250));

static class Say
{
    public static void Hello() => Console.WriteLine("Вітаю!");

    public static void Repeat(string text, int times)
    {
        for (int i = 0; i < times; i++)
        {
            Console.Write(text);
        }

        Console.WriteLine();
    }

    public static int Answer() => 42;

    public static string Money(int amount) => $"{amount} грн";
}
