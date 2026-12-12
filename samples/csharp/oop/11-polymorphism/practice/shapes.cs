// Фігури: спільний ToString використовує віртуальні властивості
Shape[] shapes = [new Circle(2), new Rectangle(3, 5), new Triangle(6, 3)];
double total = 0;
Shape largest = shapes[0];

foreach (Shape shape in shapes)
{
    Console.WriteLine(shape);
    total += shape.Area;

    if (shape.Area > largest.Area)
    {
        largest = shape;
    }
}

Console.WriteLine($"загальна площа: {total:F2}");
Console.WriteLine($"найбільша: {largest}");

class Shape
{
    public virtual string Name => "фігура";

    public virtual double Area => 0;

    public override string ToString() => $"{Name}, площа {Area:F2}";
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

class Triangle : Shape
{
    private readonly double _side;
    private readonly double _height;

    public Triangle(double side, double height)
    {
        _side = side;
        _height = height;
    }

    public override string Name => "трикутник";

    public override double Area => _side * _height / 2;
}
