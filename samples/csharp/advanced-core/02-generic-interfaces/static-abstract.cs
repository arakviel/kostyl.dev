// Інтерфейс вимагає від типу назву й спосіб створити об'єкт
Show<Circle>(2);
Show<Square>(3);

static void Show<T>(double size) where T : IShape<T>
{
    T shape = T.Create(size);
    Console.WriteLine($"{T.Name}: площа {shape.Area():F2}");
}

interface IShape<TSelf> where TSelf : IShape<TSelf>
{
    static abstract string Name { get; }

    static abstract TSelf Create(double size);

    double Area();
}

class Circle : IShape<Circle>
{
    private readonly double _radius;

    public Circle(double radius) => _radius = radius;

    public static string Name => "коло";

    public static Circle Create(double size) => new Circle(size);

    public double Area() => Math.PI * _radius * _radius;
}

class Square : IShape<Square>
{
    private readonly double _side;

    public Square(double side) => _side = side;

    public static string Name => "квадрат";

    public static Square Create(double size) => new Square(size);

    public double Area() => _side * _side;
}
