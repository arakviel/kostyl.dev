// Порядок ініціалізації: початкові значення полів, потім тіло конструктора
Console.WriteLine("--- new Widget()");
Widget first = new Widget();
Console.WriteLine("--- new Widget(5)");
Widget second = new Widget(5);

class Widget
{
    private int _a = Trace("початкове значення _a", 1);
    private int _b;
    private int _c = Trace("початкове значення _c", 3);

    public Widget() : this(0)
    {
        Console.WriteLine("  тіло Widget()");
    }

    public Widget(int b)
    {
        Console.WriteLine($"  початок тіла Widget(int), _a = {_a}, _c = {_c}");
        _b = b;
    }

    private static int Trace(string what, int value)
    {
        Console.WriteLine($"  {what} = {value}");
        return value;
    }
}
