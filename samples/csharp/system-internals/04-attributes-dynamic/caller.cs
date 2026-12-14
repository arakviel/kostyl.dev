// Атрибути інформації про виклик: значення підставляє компілятор
using System.Runtime.CompilerServices;

new Account().Register(-5);

static class Log
{
    public static void Write(string message,
        [CallerMemberName] string member = "",
        [CallerLineNumber] int line = 0)
    {
        Console.WriteLine($"{message} (метод {member}, рядок {line})");
    }
}

static class Check
{
    public static void Require(bool condition,
        [CallerArgumentExpression(nameof(condition))] string expression = "")
    {
        if (!condition)
        {
            Console.WriteLine($"умова не виконана: {expression}");
        }
    }
}

class Account
{
    public void Register(int age)
    {
        Log.Write("реєстрація");
        Check.Require(age > 0);
        Check.Require(age is > 13 and < 100);
    }
}
