// record struct змінний, readonly record struct — ні
Point point = new Point(1, 2);
Point copy = point;
copy.X = 99;

Console.WriteLine(point);
Console.WriteLine(copy);

Size size = new Size(3, 4);
Size wider = size with { Width = 30 };

Console.WriteLine(wider);
Console.WriteLine(default(Size));

record struct Point(int X, int Y);

readonly record struct Size(int Width, int Height);
