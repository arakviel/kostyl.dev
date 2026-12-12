// Абстрактний клас оголошує, що вміє кожна фігура, а похідні визначають, як
Shape[] shapes = [new Circle(2), new Rectangle(3, 4)];

foreach (Shape shape in shapes)
{
    Console.WriteLine(shape);
}

abstract class Shape
{
    public abstract string Name { get; }

    public abstract double Area { get; }

    public override string ToString() => $"{Name}: площа {Area:F2}";
}

class Circle : Shape
{
    private readonly double _radius;

    public Circle(double radius) => _radius = radius;

    public override string Name => "круг";

    public override double Area => Math.PI * _radius * _radius;
}

class Rectangle : Shape
{
    private readonly double _width;
    private readonly double _height;

    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public override string Name => "прямокутник";

    public override double Area => _width * _height;
}
