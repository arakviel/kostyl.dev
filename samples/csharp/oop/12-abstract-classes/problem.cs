// Віртуальний метод із «порожньою» реалізацією: забуте перевизначення ніхто не помітить
Shape[] shapes = [new Shape(), new Circle(2), new Triangle(3, 4)];

foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape.Name,-10} площа {shape.Area:F2}");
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
}
