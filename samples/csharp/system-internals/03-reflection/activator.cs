// Створення об'єкта, тип якого відомий лише під час виконання
#:property PublishAot=false
using System.Reflection;

Type type = typeof(Point);

object? first = Activator.CreateInstance(type);
object? second = Activator.CreateInstance(type, 2, 3);
Point third = Activator.CreateInstance<Point>();

ConstructorInfo constructor = type.GetConstructor([typeof(int), typeof(int)])!;
object fourth = constructor.Invoke([5, 8]);

Console.WriteLine($"{first} {second} {third} {fourth}");

try
{
    Activator.CreateInstance(type, "x");
}
catch (MissingMethodException)
{
    Console.WriteLine("такого конструктора немає");
}

class Point
{
    public Point()
    {
    }

    public Point(int x, int y) => (X, Y) = (x, y);

    public int X { get; }

    public int Y { get; }

    public override string ToString() => $"({X}; {Y})";
}
