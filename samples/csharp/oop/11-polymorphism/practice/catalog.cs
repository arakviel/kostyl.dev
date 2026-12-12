// Каталог: книги з однаковим ISBN вважаються тією самою книгою
Book[] delivery =
[
    new Book("978-1", "Кобзар"),
    new Book("978-2", "Лісова пісня"),
    new Book("978-1", "Кобзар"),
    new Book("978-3", "Тіні забутих предків"),
    new Book("978-1", "Кобзар"),
];
Dictionary<Book, int> copies = [];

foreach (Book book in delivery)
{
    copies[book] = copies.GetValueOrDefault(book) + 1;
}

foreach ((Book book, int count) in copies)
{
    Console.WriteLine($"{book}: {count} шт.");
}

Console.WriteLine($"назв: {copies.Count}, примірників: {delivery.Length}");
Console.WriteLine($"є 978-2: {copies.ContainsKey(new Book("978-2", ""))}");

class Book
{
    public string Isbn { get; }

    public string Title { get; }

    public Book(string isbn, string title)
    {
        Isbn = isbn;
        Title = title;
    }

    public override bool Equals(object? obj) => obj is Book other && Isbn == other.Isbn;

    public override int GetHashCode() => Isbn.GetHashCode();

    public override string ToString() => $"{Title} [{Isbn}]";
}
