// Атрибут генератора дозволений лише на класах
using Generators;

Console.WriteLine(new Point());

[AutoToString]
public partial struct Point
{
    public int X { get; set; }
}
