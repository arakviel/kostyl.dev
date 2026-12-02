// Виклик методу через null: виняток виникає ще до входу в метод
Rectangle? r = null;
try
{
    r!.Area();
}
catch (NullReferenceException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}

Rectangle created = new Rectangle();
created.width = 2;
created.height = 3;
Console.WriteLine($"Area() на створеному об'єкті = {created.Area()}");

class Rectangle
{
    public int width;
    public int height;

    public int Area()
    {
        Console.WriteLine("  (увійшли в Area)");
        return width * height;
    }
}
