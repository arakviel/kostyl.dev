Book[] books = new Book[3];
string[] titles = ["Дюна", "Кобзар", "Гобіт"];
string[] authors = ["Герберт", "Шевченко", "Толкін"];
for (int i = 0; i < books.Length; i++)
{
    books[i] = new Book();
    books[i].title = titles[i];
    books[i].author = authors[i];
}

foreach (string author in new[] { "Шевченко", "Франко" })
{
    Book? found = FindByAuthor(books, author);
    Console.WriteLine($"{author}: {found?.title ?? "не знайдено"}");
}

static Book? FindByAuthor(Book[] books, string author)
{
    foreach (Book b in books)
    {
        if (b.author == author)
        {
            return b;
        }
    }
    return null;
}

class Book
{
    public string title = "";
    public string author = "";
}
