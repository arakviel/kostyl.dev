// Як абстрактні типи й члени записані в метаданих
Shape shape = new Square(3);
Console.WriteLine(shape.Area);

abstract class Shape
{
    public abstract double Area { get; }
}

class Square : Shape
{
    private readonly double _side;

    public Square(double side) => _side = side;

    public override double Area => _side * _side;
}

static class Units
{
    public const string Area = "см²";
}
