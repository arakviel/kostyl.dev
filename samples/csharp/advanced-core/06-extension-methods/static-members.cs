// Статичні члени чужого типу: викликають через назву типу
Console.WriteLine(string.Line(12));

Point start = Point.Origin;
Point corner = Point.Square(3);

Console.WriteLine(start);
Console.WriteLine(corner);

record struct Point(int X, int Y);

static class Extensions
{
    extension(string)
    {
        public static string Line(int width) => new string('-', width);
    }

    extension(Point)
    {
        public static Point Origin => new Point(0, 0);

        public static Point Square(int side) => new Point(side, side);
    }
}
