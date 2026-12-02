// CS0120: метод екземпляра викликають через об'єкт, а не через ім'я типу
Console.WriteLine(Rectangle.Area());

class Rectangle
{
    public int width = 3;
    public int height = 2;

    public int Area()
    {
        return width * height;
    }
}
