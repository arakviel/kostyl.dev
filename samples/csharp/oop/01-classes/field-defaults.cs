#pragma warning disable CS0649, CS8618 // поля навмисно не ініціалізуємо: показуємо значення за замовчуванням
// Поля отримують значення за замовчуванням, локальні змінні — ні
Defaults d = new Defaults();
Console.WriteLine($"int      = {d.number}");
Console.WriteLine($"double   = {d.ratio}");
Console.WriteLine($"bool     = {d.flag}");
Console.WriteLine($"char     = код {(int)d.letter}");
Console.WriteLine($"string   = {(d.text is null ? "null" : "не null")}");
Console.WriteLine($"DateTime = {d.moment:yyyy-MM-dd}");
Console.WriteLine($"Defaults = {(d.related is null ? "null" : "не null")}");
Console.WriteLine($"int[]    = {(d.items is null ? "null" : "не null")}");

class Defaults
{
    public int number;
    public double ratio;
    public bool flag;
    public char letter;
    public string text;
    public DateTime moment;
    public Defaults related;
    public int[] items;
}
