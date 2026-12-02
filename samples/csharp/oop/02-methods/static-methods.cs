// Статичні методи належать типу, а не об'єкту: this немає
Rectangle a = Rectangle.Square(4);
Rectangle b = Rectangle.Square(5);
Console.WriteLine($"a: {a.width} x {a.height}, b: {b.width} x {b.height}");
Console.WriteLine($"площа a більша за площу b: {Rectangle.IsLarger(a, b)}");
Console.WriteLine($"площа b більша за площу a: {Rectangle.IsLarger(b, a)}");
Console.WriteLine($"a.Area() = {a.Area()}");

class Rectangle
{
    public int width;
    public int height;

    public int Area()
    {
        return width * height;
    }

    // фабричний метод: створює готовий об'єкт
    public static Rectangle Square(int side)
    {
        Rectangle result = new Rectangle();
        result.width = side;
        result.height = side;
        return result;
    }

    // обидва об'єкти приходять параметрами, this немає
    public static bool IsLarger(Rectangle first, Rectangle second)
    {
        return first.Area() > second.Area();
    }
}
