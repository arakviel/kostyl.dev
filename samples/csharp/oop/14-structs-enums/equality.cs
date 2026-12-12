// Equals за замовчуванням пакує значення в об'єкти, типізований Equals — ні
Plain a = new Plain { X = 1, Y = 2 };
Plain b = new Plain { X = 1, Y = 2 };
Point c = new Point(1, 2);
Point d = new Point(1, 2);

Console.WriteLine($"Plain.Equals: {a.Equals(b)}");
Console.WriteLine($"Point ==: {c == d}, !=: {c != d}");

long start = GC.GetAllocatedBytesForCurrentThread();
a.Equals(b);
long plain = GC.GetAllocatedBytesForCurrentThread() - start;

start = GC.GetAllocatedBytesForCurrentThread();
c.Equals(d);
long typed = GC.GetAllocatedBytesForCurrentThread() - start;

Console.WriteLine($"Plain.Equals виділяє {plain} Б");
Console.WriteLine($"Point.Equals виділяє {typed} Б");

struct Plain
{
    public int X { get; set; }

    public int Y { get; set; }
}

readonly struct Point : IEquatable<Point>
{
    public int X { get; }

    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool Equals(Point other) => X == other.X && Y == other.Y;

    public override bool Equals(object? obj) => obj is Point other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public static bool operator ==(Point left, Point right) => left.Equals(right);

    public static bool operator !=(Point left, Point right) => !left.Equals(right);
}
