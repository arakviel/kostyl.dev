// Які властивості потраплять у згенерований ToString
using Generators;

Console.WriteLine(new Book { Title = "Кобзар", Year = 1840 });

[AutoToString]
public partial class Book
{
    public string Title { get; set; } = "";

    public int Year { get; set; }

    public int Age => 2026 - Year;

    public static int Count { get; set; }

    private string Code { get; set; } = "A1";
}
