// Перевантаження методів класу: однакове ім'я, різні параметри
Rectangle r = new Rectangle();
r.width = 10;
r.height = 4;

r.Scale(2);
Console.WriteLine($"Scale(2):       {r.width} x {r.height}");
r.Scale(2, 3);
Console.WriteLine($"Scale(2, 3):    {r.width} x {r.height}");
r.Scale(0.5);
Console.WriteLine($"Scale(0.5):     {r.width} x {r.height}");

class Rectangle
{
    public int width;
    public int height;

    public void Scale(int factor)
    {
        width *= factor;
        height *= factor;
    }

    public void Scale(int widthFactor, int heightFactor)
    {
        width *= widthFactor;
        height *= heightFactor;
    }

    public void Scale(double factor)
    {
        width = (int)Math.Round(width * factor);
        height = (int)Math.Round(height * factor);
    }
}
