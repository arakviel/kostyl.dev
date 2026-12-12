Library library = new Library();
library.Add(new Book { Title = "Кобзар", Author = "Шевченко" });
library.Add(new Book { Title = "Велесова книга" });

Print("Кобзар");
Print("Велесова книга");
Print("Місто");

void Print(string title)
{
    Book book = library.Find(title);
    Console.WriteLine($"{book.Title}, {book.Author.ToUpper()}");
}

class Book
{
    public string Title { get; set; }

    public string Author { get; set; }
}

class Library
{
    private readonly List<Book> _books = [];

    public void Add(Book book) => _books.Add(book);

    public Book Find(string title)
    {
        foreach (Book book in _books)
        {
            if (book.Title == title)
            {
                return book;
            }
        }

        return null;
    }
}
