// Коли виконуються початкові значення static-полів і статичний конструктор
Console.WriteLine("початок програми");
Logger? none = null;
Console.WriteLine($"змінна типу Logger оголошена, none is null: {none is null}");
Console.WriteLine("перше звернення до Logger:");
Logger.Write("перший рядок");
Logger.Write("другий рядок");

class Logger
{
    private static int _lines = Trace("початкове значення _lines", 0);
    private static string _prefix = "[log] ";
    private static int _limit = Trace("початкове значення _limit", 100);

    static Logger()
    {
        Console.WriteLine($"  тіло статичного конструктора: _lines = {_lines}, _limit = {_limit}");
        _prefix = "[LOG] ";
    }

    public static void Write(string text)
    {
        _lines++;
        Console.WriteLine($"{_prefix}{_lines}: {text}");
    }

    private static int Trace(string what, int value)
    {
        Console.WriteLine($"  {what} = {value}");
        return value;
    }
}
