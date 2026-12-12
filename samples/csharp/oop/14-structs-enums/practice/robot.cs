Position position = new Position(0, 0);
HashSet<Position> visited = [position];
string route = "RRULLDDR";

foreach (char command in route)
{
    Direction direction = command switch
    {
        'U' => Direction.Up,
        'D' => Direction.Down,
        'L' => Direction.Left,
        'R' => Direction.Right,
        _ => throw new ArgumentOutOfRangeException(nameof(route))
    };

    position += Step(direction);
    bool isNew = visited.Add(position);

    Console.WriteLine($"{direction,-5} {position}{(isNew ? "" : " тут уже були")}");
}

Console.WriteLine($"різних клітинок: {visited.Count}");
Console.WriteLine($"повернувся на старт: {position == new Position(0, 0)}");

Position Step(Direction direction) => direction switch
{
    Direction.Up => new Position(0, 1),
    Direction.Down => new Position(0, -1),
    Direction.Left => new Position(-1, 0),
    Direction.Right => new Position(1, 0),
    _ => throw new ArgumentOutOfRangeException(nameof(direction))
};

enum Direction
{
    Up,
    Down,
    Left,
    Right
}

readonly record struct Position(int X, int Y)
{
    public static Position operator +(Position left, Position right) =>
        new Position(left.X + right.X, left.Y + right.Y);

    public override string ToString() => $"({X}, {Y})";
}
