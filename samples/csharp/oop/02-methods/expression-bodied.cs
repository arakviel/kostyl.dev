// Метод з одним виразом можна записати через =>
Rectangle r = new Rectangle();
r.width = 6;
r.height = 4;
Console.WriteLine($"Area = {r.Area()}, IsSquare = {r.IsSquare()}, Describe = {r.Describe()}");
r.Resize(5, 5);
Console.WriteLine($"Describe = {r.Describe()}, IsSquare = {r.IsSquare()}");

class Rectangle
{
    public int width;
    public int height;

    public int Area() => width * height;
    public bool IsSquare() => width == height;
    public string Describe() => $"{width} x {height}";
    public void Resize(int newWidth, int newHeight) => (width, height) = (newWidth, newHeight);
}
