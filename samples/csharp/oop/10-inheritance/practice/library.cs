// Практичне завдання 1: бібліотечний каталог
Item[] items = [new Book("Кобзар", 1840, "Шевченко"), new Magazine("Наука", 2024, 7)];

foreach (Item item in items)
{
    Console.WriteLine(item.Describe());
}

foreach (Item item in items)
{
    if (item is Book book)
    {
        Console.WriteLine(book.Describe());
    }
    else if (item is Magazine magazine)
    {
        Console.WriteLine(magazine.Describe());
    }
}

class Item
{
    public string Title { get; }
    public int Year { get; }

    public Item(string title, int year)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        (Title, Year) = (title, year);
    }

    public string Describe() => $"{Title} ({Year})";
}

class Book : Item
{
    public string Author { get; }

    public Book(string title, int year, string author) : base(title, year) => Author = author;

    public new string Describe() => $"{base.Describe()}, автор: {Author}";
}

class Magazine : Item
{
    public int Issue { get; }

    public Magazine(string title, int year, int issue) : base(title, year) => Issue = issue;

    public new string Describe() => $"{base.Describe()}, випуск {Issue}";
}
