// Вибір за типом: switch поза типами та віртуальний метод усередині
Shape[] shapes = [new Square(2), new Rectangle(2, 3)];

foreach (Shape shape in shapes)
{
    Console.WriteLine($"{Describe(shape)}, площа {shape.Area()}");
}

static string Describe(Shape shape) => shape switch
{
    Square { Side: var side } => $"квадрат {side}",
    Rectangle(var width, var height) => $"прямокутник {width}×{height}",
    _ => "невідома фігура"
};

abstract record Shape
{
    public abstract int Area();
}

record Square(int Side) : Shape
{
    public override int Area() => Side * Side;
}

record Rectangle(int Width, int Height) : Shape
{
    public override int Area() => Width * Height;
}
