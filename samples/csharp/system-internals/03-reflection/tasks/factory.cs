// Створити фігуру за назвою класу
#:property PublishAot=false
using System.Reflection;

Dictionary<string, Type> shapes = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => t.IsAssignableTo(typeof(Shape)) && !t.IsAbstract)
    .ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);

foreach (string name in new[] { "circle", "Square", "Triangle" })
{
    if (shapes.TryGetValue(name, out Type? type))
    {
        Shape shape = (Shape)Activator.CreateInstance(type, 2.0)!;
        Console.WriteLine($"{type.Name}: {shape.Area:F2}");
    }
    else
    {
        Console.WriteLine($"невідома фігура: {name}");
    }
}

abstract class Shape(double size)
{
    protected double Size => size;

    public abstract double Area { get; }
}

class Circle(double size) : Shape(size)
{
    public override double Area => Math.PI * Size * Size;
}

class Square(double size) : Shape(size)
{
    public override double Area => Size * Size;
}
