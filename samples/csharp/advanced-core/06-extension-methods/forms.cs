// Що можна розширити: структуру, клас, перелік, інтерфейс, масив
Console.WriteLine(7.IsEven());
Console.WriteLine("ab".Repeat(3));
Console.WriteLine(Level.Low.Next());

Book book = new Book("Місто", 200);
Console.WriteLine(book.WithTax(20));

int[] numbers = [4, 8, 15];
Console.WriteLine(numbers.Middle());

string? nothing = null;
Console.WriteLine(nothing.OrDash());

Func<int, string> laugh = "ха".Repeat;
Console.WriteLine(laugh(3));

enum Level { Low, Middle, High }

interface IPriced
{
    int Price { get; }
}

record Book(string Title, int Price) : IPriced;

static class Extensions
{
    public static bool IsEven(this int number) => number % 2 == 0;

    public static string Repeat(this string text, int times)
    {
        string result = "";

        for (int i = 0; i < times; i++)
        {
            result += text;
        }

        return result;
    }

    public static Level Next(this Level level) => level == Level.High ? level : level + 1;

    public static int WithTax(this IPriced item, int percent) => item.Price + item.Price * percent / 100;

    public static T Middle<T>(this T[] items) => items[items.Length / 2];

    public static string OrDash(this string? text) => text ?? "—";
}
