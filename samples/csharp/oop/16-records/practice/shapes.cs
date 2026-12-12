Shape[] shapes =
[
    new Circle("червоний", 2),
    new Rectangle("синій", 3, 4),
    new Square("синій", 5),
    new Circle("червоний", 2),
];

foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape} -> {shape.Area():F2}");
}

HashSet<Shape> unique = [.. shapes];
Console.WriteLine($"різних фігур: {unique.Count}");

Shape repainted = shapes[2] with { Color = "зелений" };
Console.WriteLine(repainted);

abstract record Shape(string Color)
{
    public abstract double Area();
}

record Circle(string Color, double Radius) : Shape(Color)
{
    public override double Area() => Math.PI * Radius * Radius;
}

record Rectangle(string Color, double Width, double Height) : Shape(Color)
{
    public override double Area() => Width * Height;
}

record Square(string Color, double Side) : Shape(Color)
{
    public override double Area() => Side * Side;
}
