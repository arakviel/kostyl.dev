// C# 15: закрита ієрархія, гілка _ не потрібна
Shape[] shapes = [new Circle(2), new Square(1), new Square(3)];

foreach (Shape shape in shapes)
{
    Console.WriteLine(shape switch
    {
        Circle(var radius) => $"коло {radius}",
        Square { Side: > 1 } square => $"великий квадрат {square.Side}",
        Square => "малий квадрат"
    });
}

closed record Shape;

sealed record Circle(int Radius) : Shape;

sealed record Square(int Side) : Shape;
