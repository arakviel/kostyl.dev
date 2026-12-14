// Кількість властивостей відома під час компіляції
using Generators;

Console.WriteLine(Point.PropertyCount);
Console.WriteLine(Marker.PropertyCount);

[Countable]
public partial class Point
{
    public int X { get; set; }

    public int Y { get; set; }
}

[Countable]
public partial class Marker;
