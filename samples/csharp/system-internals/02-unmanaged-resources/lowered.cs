// Те саме, що using, записане вручну
Printer? printer = new();

try
{
    printer.Print("перший рядок");
}
finally
{
    if (printer != null)
    {
        ((IDisposable)printer).Dispose();
    }
}

class Printer : IDisposable
{
    public void Print(string text) => Console.WriteLine(text);

    void IDisposable.Dispose() => Console.WriteLine("принтер звільнено");
}
