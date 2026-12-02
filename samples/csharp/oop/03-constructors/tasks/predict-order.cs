// Розв'язок «Спробуйте: порядок ініціалізації»
Console.WriteLine("--- new Chain(7)");
Chain chain = new Chain(7);
Console.WriteLine($"--- результат: {chain.Describe()}");

class Chain
{
    private int _x = Mark("початкове значення _x", 10);
    private int _y = Mark("початкове значення _y", 20);

    public Chain() : this(0)
    {
        Console.WriteLine("  тіло Chain()");
    }

    public Chain(int value) : this(value, value * 2)
    {
        Console.WriteLine("  тіло Chain(int)");
    }

    public Chain(int x, int y)
    {
        Console.WriteLine($"  тіло Chain(int, int), поля до присвоєння: _x = {_x}, _y = {_y}");
        _x = x;
        _y = y;
    }

    public string Describe() => $"_x = {_x}, _y = {_y}";

    private static int Mark(string what, int value)
    {
        Console.WriteLine($"  {what} = {value}");
        return value;
    }
}
