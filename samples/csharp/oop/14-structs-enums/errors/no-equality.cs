Point first = new Point { X = 1 };
Point second = new Point { X = 1 };

Console.WriteLine(first == second);

struct Point
{
    public int X { get; set; }
}
