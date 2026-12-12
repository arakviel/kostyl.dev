// Як структура й перелічення виглядають у метаданих та IL
Point origin = default;
Point point = new Point(1);
object boxed = point;
Light light = Light.Green;

Console.WriteLine($"{origin.x} {boxed.GetType().Name} {light}");

struct Point
{
    public int x;

    public Point(int value) => x = value;
}

enum Light
{
    Red,
    Green
}
