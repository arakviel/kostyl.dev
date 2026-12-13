// Позиційний шаблон для власного класу та чужого типу
Rectangle[] rectangles = [new(4, 4), new(10, 2), new(3, 8)];

foreach (Rectangle rectangle in rectangles)
{
    Console.WriteLine(rectangle switch
    {
        var (w, h) when w == h => $"квадрат {w}",
        (> 5, _) => "широкий",
        _ => "високий"
    });
}

Version[] versions = [new(0, 9), new(1, 0), new(3, 2)];

foreach (Version version in versions)
{
    Console.WriteLine(version switch
    {
        (0, _) => $"{version}: передреліз",
        (1, 0) => $"{version}: перший реліз",
        (var major, _) => $"{version}: гілка {major}"
    });
}

class Rectangle
{
    private readonly int _width;
    private readonly int _height;

    public Rectangle(int width, int height) => (_width, _height) = (width, height);

    public void Deconstruct(out int width, out int height) => (width, height) = (_width, _height);
}

static class VersionExtensions
{
    public static void Deconstruct(this Version version, out int major, out int minor) =>
        (major, minor) = (version.Major, version.Minor);
}
