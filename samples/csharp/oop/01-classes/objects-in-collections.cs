// Об'єкти в колекціях: список зберігає посилання
List<Book> books = [];
books.Add(MakeBook("Дюна", "Герберт", 688));
books.Add(MakeBook("Маленький принц", "Сент-Екзюпері", 96));
books.Add(MakeBook("Володар перснів", "Толкін", 1178));

foreach (Book b in books)
{
    b.pages += 10;                 // змінює об'єкти у списку: це посилання, а не копії
}
foreach (Book b in books)
{
    Console.WriteLine($"{b.title}: {b.pages}");
}

Book first = books[0];
first.title = "Дюна (оновлено)";
Console.WriteLine($"books[0].title = {books[0].title}");

// той самий об'єкт у двох колекціях
Dictionary<string, Book> byAuthor = [];
foreach (Book b in books)
{
    byAuthor[b.author] = b;
}
byAuthor["Герберт"].pages = 1;
Console.WriteLine($"books[0].pages = {books[0].pages} (змінили через словник)");

// пошук найбільшої книги циклом
Book longest = books[0];
foreach (Book b in books)
{
    if (b.pages > longest.pages)
    {
        longest = b;
    }
}
Console.WriteLine($"найбільша: {longest.title}");

static Book MakeBook(string title, string author, int pages)
{
    Book b = new Book();
    b.title = title;
    b.author = author;
    b.pages = pages;
    return b;
}

class Book
{
    public string title = "";
    public string author = "";
    public int pages;
}
