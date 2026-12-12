// int? — окремий тип, string? — той самий string із позначкою для компілятора
Console.WriteLine(typeof(int));
Console.WriteLine(typeof(int?));

string? maybe = "Львів";
string sure = "Одеса";
Console.WriteLine(maybe.GetType() == sure.GetType());

int? optional = 5;
Printer.Print(5);
Printer.Print(optional);

static class Printer
{
    public static void Print(int value) => Console.WriteLine($"Print(int): {value}");

    public static void Print(int? value) => Console.WriteLine($"Print(int?): {value}");
}
