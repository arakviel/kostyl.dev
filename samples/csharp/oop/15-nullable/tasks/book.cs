Book first = new Book("Кобзар", "Шевченко");
Book second = new Book("Тигролови", "Багряний") { Subtitle = "роман" };

Console.WriteLine(first.Describe());
Console.WriteLine(second.Describe());

class Book
{
    public Book(string title, string author)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        Title = title;
        Author = author;
    }

    public string Title { get; }

    public string Author { get; }

    public string? Subtitle { get; init; }

    public string Describe() =>
        Subtitle is null ? $"{Title}, {Author}" : $"{Title}: {Subtitle}, {Author}";
}
