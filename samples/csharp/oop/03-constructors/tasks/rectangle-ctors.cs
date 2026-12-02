// Розв'язок «Спробуйте: три конструктори»
Rectangle general = new Rectangle(6, 4);
Rectangle square = new Rectangle(5);
Rectangle unit = new Rectangle();

Console.WriteLine(general.Describe());
Console.WriteLine(square.Describe());
Console.WriteLine(unit.Describe());

class Rectangle
{
    private int _width;
    private int _height;

    public Rectangle(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        _width = width;
        _height = height;
    }

    public Rectangle(int side) : this(side, side)
    {
    }

    public Rectangle() : this(1)
    {
    }

    public string Describe()
    {
        return $"{_width} x {_height}, площа {_width * _height}";
    }
}
