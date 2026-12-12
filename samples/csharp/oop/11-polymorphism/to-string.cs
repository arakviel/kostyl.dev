// ToString викликають WriteLine, інтерполяція та string.Join
Draft draft = new Draft();
Book book = new Book("Кобзар", 1840);
List<Book> books = [book, new Book("Лісова пісня", 1912)];

Console.WriteLine(draft);
Console.WriteLine(book);
Console.WriteLine($"обрано: {book}");
Console.WriteLine(string.Join("; ", books));

class Draft { }

class Book
{
    public string Title { get; }

    public int Year { get; }

    public Book(string title, int year)
    {
        Title = title;
        Year = year;
    }

    public override string ToString() => $"«{Title}», {Year}";
}
