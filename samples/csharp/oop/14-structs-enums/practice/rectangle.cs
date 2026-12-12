Rectangle original = new Rectangle(4, 3);
Rectangle doubled = original.Scale(2);
Rectangle same = new Rectangle(4, 3);

Console.WriteLine($"оригінал: {original}");
Console.WriteLine($"збільшений: {doubled}");
Console.WriteLine($"original == same: {original == same}");
Console.WriteLine($"original == doubled: {original == doubled}");
Console.WriteLine($"default: {default(Rectangle)}");

readonly record struct Rectangle(double Width, double Height)
{
    public double Area => Width * Height;

    public Rectangle Scale(double factor) => new Rectangle(Width * factor, Height * factor);

    public override string ToString() => $"{Width}x{Height}, площа {Area}";
}
