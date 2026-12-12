// string і string? не розрізняються в сигнатурі
Printer.Print("Київ");

static class Printer
{
    public static void Print(string value) => Console.WriteLine(value);

    public static void Print(string? value) => Console.WriteLine(value);
}
