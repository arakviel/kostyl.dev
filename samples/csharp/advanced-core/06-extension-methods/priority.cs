// Хто перемагає: метод класу та тип змінної
Printer printer = new Printer();
printer.Print();
PrinterExtensions.Print(printer);

Animal pet = new Dog();
Console.WriteLine(pet.Describe());
Console.WriteLine(((Dog)pet).Describe());

class Printer
{
    public void Print() => Console.WriteLine("метод класу");
}

class Animal
{
}

class Dog : Animal
{
}

static class PrinterExtensions
{
    public static void Print(this Printer printer) => Console.WriteLine("метод розширення");

    public static string Describe(this Animal animal) => "тварина";

    public static string Describe(this Dog dog) => "собака";
}
