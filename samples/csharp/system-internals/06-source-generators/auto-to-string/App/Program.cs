// ToString для Book пише генератор під час збирання
using Generators;

Book book = new() { Title = "Кобзар", Year = 1840 };
Console.WriteLine(book);

[AutoToString]
public partial class Book
{
    public string Title { get; set; } = "";

    public int Year { get; set; }
}
