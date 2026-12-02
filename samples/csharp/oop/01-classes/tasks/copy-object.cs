Point original = new Point();
original.x = 3;
original.y = 4;

Point alias = original;
Point copy = Copy(original);

original.x = 100;
Console.WriteLine($"original = ({original.x}, {original.y})");
Console.WriteLine($"alias    = ({alias.x}, {alias.y})  <- той самий об'єкт");
Console.WriteLine($"copy     = ({copy.x}, {copy.y})  <- незалежна копія");

static Point Copy(Point p)
{
    Point result = new Point();
    result.x = p.x;
    result.y = p.y;
    return result;
}

class Point
{
    public int x;
    public int y;
}
