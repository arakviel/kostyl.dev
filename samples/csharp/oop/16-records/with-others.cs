// with працює не лише із записами
Size size = new Size { Width = 1, Height = 2 };
Size wide = size with { Width = 10 };
Console.WriteLine($"{size.Width} -> {wide.Width}");

var student = new { Name = "Олена", Course = 1 };
var promoted = student with { Course = 2 };
Console.WriteLine(promoted);

struct Size
{
    public int Width;
    public int Height;
}
