// Кожен закритий тип має власні статичні поля й статичний конструктор
Ticket<int>.Issue();
Ticket<int>.Issue();
Ticket<string>.Issue();
Ticket<int>.Issue();

class Ticket<T>
{
    private static int _last;

    static Ticket() => Console.WriteLine($"статичний конструктор Ticket<{typeof(T).Name}>");

    public static void Issue()
    {
        _last++;
        Console.WriteLine($"  {typeof(T).Name}: талон {_last}");
    }
}
