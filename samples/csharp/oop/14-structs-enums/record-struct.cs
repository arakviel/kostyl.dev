// record struct: Equals, ==, GetHashCode і ToString пише компілятор
Point first = new Point(1, 2);
Point second = new Point(1, 2);
Point moved = first with { X = 5 };

Console.WriteLine(first);
Console.WriteLine(first == second);
Console.WriteLine(moved);

readonly record struct Point(int X, int Y);
