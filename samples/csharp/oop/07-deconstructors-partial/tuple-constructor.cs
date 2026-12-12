// Конструктор і Deconstruct — дзеркальні операції
Point point = new Point(3, 4);
var (x, y) = point;
Console.WriteLine($"x = {x}, y = {y}");

class Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y) => (X, Y) = (x, y);

    public void Deconstruct(out int x, out int y) => (x, y) = (X, Y);
}
