// Як компілятор викликає методи: екземплярний через callvirt з this, статичний через call
Rectangle r = Rectangle.Square(3);
int area = r.Area();
bool larger = Rectangle.IsLarger(r, r);
Console.WriteLine($"{area} {larger}");

class Rectangle
{
    public int width;
    public int height;

    public int Area()
    {
        return width * height;
    }

    public static Rectangle Square(int side)
    {
        Rectangle result = new Rectangle();
        result.width = side;
        result.height = side;
        return result;
    }

    public static bool IsLarger(Rectangle first, Rectangle second)
    {
        return first.Area() > second.Area();
    }
}
