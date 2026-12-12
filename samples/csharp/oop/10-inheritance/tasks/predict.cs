// Розв'язок «Спробуйте: що надрукує програма»
Printer printer = new ColorPrinter();
ColorPrinter color = (ColorPrinter)printer;

printer.Print();
color.Print();
printer.PrintTwice();
color.PrintTwice();

class Printer
{
    public void Print() => Console.WriteLine("чорно-білий");

    public void PrintTwice()
    {
        Print();
        Print();
    }
}

class ColorPrinter : Printer
{
    public new void Print() => Console.WriteLine("кольоровий");
}
