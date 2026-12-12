// Віртуальні властивості: кожна фігура сама знає назву й площу
Shape[] shapes = [new Rectangle(3, 4), new Circle(1), new Square(2)];

foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape.Name,-12} площа {shape.Area:F2}");
}

class Shape
{
    public virtual string Name => "фігура";

    public virtual double Area => 0;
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

class Square : Rectangle
{
    public Square(double side) : base(side, side) { }

    public override string Name => "квадрат";
}
