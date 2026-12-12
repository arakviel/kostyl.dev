// Та сама програма зі структурою: змінна current — незалежна копія
Position start = new Position(0, 0);
Position current = start;

current.Move(3, 4);

Console.WriteLine($"старт: {start}");
Console.WriteLine($"зараз: {current}");

struct Position
{
    public int X { get; private set; }

    public int Y { get; private set; }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Move(int dx, int dy)
    {
        X += dx;
        Y += dy;
    }

    public override string ToString() => $"({X}, {Y})";
}
