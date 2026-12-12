// Усі способи отримати значення структури
Size first = new Size(3, 4);
Size second = new(5, 6);
Size third = new Size { Width = 7 };
Size fourth = new Size();
Size fifth = default;

Console.WriteLine($"{first} {second} {third} {fourth} {fifth}");

struct Size
{
    public int Width { get; set; }

    public int Height { get; set; }

    public Size(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public override string ToString() => $"{Width}x{Height}";
}
