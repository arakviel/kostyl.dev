// Практичне завдання 1: прямокутник, який розкладається двома способами
List<Rectangle> rectangles =
[
    new Rectangle(0, 0, 4, 3),
    new Rectangle(2, 1, 5, 5),
];

foreach (var (width, height) in rectangles)
{
    Console.WriteLine($"{width} x {height}");
}

var (x, y, _, _) = rectangles[1];
Console.WriteLine($"кут другого: ({x}; {y})");

class Rectangle
{
    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public int Height { get; }

    public Rectangle(int x, int y, int width, int height) =>
        (X, Y, Width, Height) = (x, y, width, height);

    public void Deconstruct(out int width, out int height) =>
        (width, height) = (Width, Height);

    public void Deconstruct(out int x, out int y, out int width, out int height) =>
        (x, y, width, height) = (X, Y, Width, Height);
}
