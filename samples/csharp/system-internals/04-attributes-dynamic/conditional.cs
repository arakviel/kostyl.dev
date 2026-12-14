// [Conditional]: виклики методу є лише тоді, коли визначено символ
using System.Diagnostics;

int total = 0;

for (int i = 1; i <= 3; i++)
{
    total += i;
    Trace($"крок {i}: сума {total}", ++Log.Calls);
}

Console.WriteLine($"сума: {total}, разів обчислено аргументи: {Log.Calls}");

[Conditional("DEBUG")]
static void Trace(string message, int number)
{
    Console.WriteLine($"[{number}] {message}");
}

static class Log
{
    public static int Calls;
}
