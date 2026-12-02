// CS0120: статичний метод не має this, тому поле екземпляра йому недоступне
Console.WriteLine(Rectangle.Area());

class Rectangle
{
    public int width = 3;
    public int height = 2;

    public static int Area()
    {
        return width * height;
    }
}
