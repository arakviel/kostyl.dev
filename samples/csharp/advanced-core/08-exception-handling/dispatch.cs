// ExceptionDispatchInfo кидає збережений виняток, не втрачаючи стека
using System.Runtime.ExceptionServices;

ExceptionDispatchInfo? saved = null;

try
{
    Load();
}
catch (FormatException ex)
{
    saved = ExceptionDispatchInfo.Capture(ex);
}

Console.WriteLine("прибирання закінчено");

try
{
    saved?.Throw();
}
catch (FormatException ex)
{
    foreach (string line in ex.StackTrace!.Split('\n'))
    {
        // шлях до файла залежить від машини, тому його прибираємо
        int at = line.IndexOf(" in /", StringComparison.Ordinal);
        Console.WriteLine(at >= 0 ? line[..at] : line.TrimEnd('\r'));
    }
}

static void Load() => int.Parse("abc");
