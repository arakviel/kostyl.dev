List<Point> points = [new Point()];
points[0].X = 5;

foreach (Point point in points)
{
    point.X = 1;
}

struct Point
{
    public int X { get; set; }
}
