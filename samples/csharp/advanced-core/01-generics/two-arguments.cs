// Той самий інтерфейс із різними аргументами — це різні інтерфейси
Printer printer = new Printer();

((IPrinter<int>)printer).Print(5);
((IPrinter<string>)printer).Print("п'ять");
printer.Print(7);
printer.Print("сім");

interface IPrinter<T>
{
    void Print(T value);
}

class Printer : IPrinter<int>, IPrinter<string>
{
    public void Print(int value) => Console.WriteLine($"число: {value}");

    public void Print(string value) => Console.WriteLine($"рядок: {value}");
}
