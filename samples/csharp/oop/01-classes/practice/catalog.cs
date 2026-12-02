// Практичне завдання 1: каталог бібліотеки
List<Book> catalog = [];
Add(catalog, "Дюна", "Герберт", 1965, 688);
Add(catalog, "Месіяд Дюни", "Герберт", 1969, 336);
Add(catalog, "Гобіт", "Толкін", 1937, 310);
Add(catalog, "Володар перснів", "Толкін", 1954, 1178);
Add(catalog, "Кобзар", "Шевченко", 1840, 240);

int totalPages = 0;
foreach (Book b in catalog)
{
    totalPages += b.pages;
}
Console.WriteLine($"усього книг: {catalog.Count}, сторінок: {totalPages}");

Console.WriteLine("до 1950 року:");
foreach (Book b in catalog)
{
    if (b.year < 1950)
    {
        Console.WriteLine($"  {b.year} {b.title}");
    }
}

Dictionary<string, int> perAuthor = [];
List<string> authors = [];                      // автори в порядку першої появи
foreach (Book b in catalog)
{
    if (!perAuthor.ContainsKey(b.author))
    {
        authors.Add(b.author);
    }
    perAuthor[b.author] = perAuthor.GetValueOrDefault(b.author) + 1;
}
foreach (string author in authors)
{
    Console.WriteLine($"{author}: {perAuthor[author]} кн.");
}

Book thickest = catalog[0];
foreach (Book b in catalog)
{
    if (b.pages > thickest.pages)
    {
        thickest = b;
    }
}
Console.WriteLine($"найтовща: {thickest.title} ({thickest.pages} с.)");

static void Add(List<Book> list, string title, string author, int year, int pages)
{
    Book b = new Book();
    b.title = title;
    b.author = author;
    b.year = year;
    b.pages = pages;
    list.Add(b);
}

class Book
{
    public string title = "";
    public string author = "";
    public int year;
    public int pages;
}
