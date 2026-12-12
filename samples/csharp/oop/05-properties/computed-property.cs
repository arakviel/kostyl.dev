// Обчислювана властивість не зберігає значення, а рахує його під час читання
Rectangle rectangle = new Rectangle();
rectangle.Width = 4;
rectangle.Height = 3;
Console.WriteLine($"{rectangle.Width} x {rectangle.Height}: площа {rectangle.Area}, квадрат: {rectangle.IsSquare}");

rectangle.Width = 3;
Console.WriteLine($"{rectangle.Width} x {rectangle.Height}: площа {rectangle.Area}, квадрат: {rectangle.IsSquare}");

class Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }

    public int Area => Width * Height;
    public bool IsSquare => Width == Height;
}
