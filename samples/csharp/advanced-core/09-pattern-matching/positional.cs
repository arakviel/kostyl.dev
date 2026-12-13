// Позиційний шаблон: порядок такий, як у Deconstruct
Point[] points = [new(0, 0), new(0, 5), new(-3, 0), new(2, 2), new(4, -1)];

foreach (Point point in points)
{
    string place = point switch
    {
        (0, 0) => "початок координат",
        (0, _) => "вісь Y",
        (_, 0) => "вісь X",
        (var x, var y) when x == y => "діагональ",
        (> 0, < 0) => "IV чверть",
        _ => "інше"
    };

    Console.WriteLine($"({point.X}; {point.Y}) {place}");
}

Point p = new(3, 7);

Console.WriteLine(p is (X: > 0, Y: > 5));
Console.WriteLine(p is (3, _) { Y: > 0 });

if (p is var (a, b))
{
    Console.WriteLine(a + b);
}

record Point(int X, int Y);
