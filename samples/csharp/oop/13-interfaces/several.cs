// Один клас реалізує кілька інтерфейсів, а метод просить лише потрібний
MultiDevice device = new MultiDevice();
Printer printer = new Printer();

Send(printer);
Send(device);
Copy(device, printer);

void Send(IPrinter target) => target.Print("звіт");

void Copy(IScanner source, IPrinter target) => target.Print(source.Scan());

interface IPrinter
{
    void Print(string text);
}

interface IScanner
{
    string Scan();
}

class Printer : IPrinter
{
    public void Print(string text) => Console.WriteLine($"принтер друкує: {text}");
}

class MultiDevice : IPrinter, IScanner
{
    public void Print(string text) => Console.WriteLine($"МФП друкує: {text}");

    public string Scan() => "відскановану сторінку";
}
