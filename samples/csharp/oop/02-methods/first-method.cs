// Метод екземпляра: код, який працює з полями того об'єкта, на якому його викликали
Rectangle small = new Rectangle();
small.width = 3;
small.height = 2;

Rectangle big = new Rectangle();
big.width = 10;
big.height = 5;

Console.WriteLine($"small: площа {small.Area()}, периметр {small.Perimeter()}");
Console.WriteLine($"big:   площа {big.Area()}, периметр {big.Perimeter()}");

big.Scale(2);
Console.WriteLine($"big після Scale(2): {big.width} x {big.height}, площа {big.Area()}");
Console.WriteLine($"small не змінився:  {small.width} x {small.height}");
Console.WriteLine($"Describe: {big.Describe()}");

class Rectangle
{
    public int width;
    public int height;

    public int Area()
    {
        return width * height;
    }

    public int Perimeter()
    {
        return 2 * (width + height);
    }

    public string Describe()
    {
        return $"{width} x {height}, площа {Area()}";     // виклик іншого методу класу без крапки
    }

    public void Scale(int factor)
    {
        width *= factor;
        height *= factor;
    }
}
