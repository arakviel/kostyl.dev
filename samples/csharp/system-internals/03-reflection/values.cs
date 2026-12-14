// Читання і запис значень за іменем
#:property PublishAot=false
using System.Reflection;

Book book = new() { Title = "Кобзар", Year = 1840 };
Type type = book.GetType();

PropertyInfo title = type.GetProperty("Title")!;
Console.WriteLine(title.GetValue(book));

title.SetValue(book, "Гайдамаки");
Console.WriteLine(book.Title);

PropertyInfo year = type.GetProperty("Year")!;
year.SetValue(book, 1841);
Console.WriteLine($"init-властивість після SetValue: {book.Year}");

Console.WriteLine(book.Describe());

FieldInfo secret = type.GetField("_readers", BindingFlags.NonPublic | BindingFlags.Instance)!;
secret.SetValue(book, 1000);
Console.WriteLine(book.Describe());

Console.WriteLine(type.GetProperty("title") is null);

class Book
{
    private int _readers = 3;

    public string Title { get; set; } = "";

    public int Year { get; init; }

    public string Describe() => $"{Title}, {Year}, читачів: {_readers}";
}
