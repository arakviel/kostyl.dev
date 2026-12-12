// Практичне завдання 3: книжки в бібліотеці
LibraryBook first = new LibraryBook("Кобзар");
LibraryBook second = new LibraryBook("Місто");

Console.WriteLine($"видано: {first.Lend("Олена")}");
Console.WriteLine($"видано вдруге: {first.Lend("Тарас")}");
Console.WriteLine(first.Describe());
Console.WriteLine(second.Describe());

first.Return();
Console.WriteLine(first.Describe());
Console.WriteLine($"усього книжок: {LibraryBook.Total}");

class LibraryBook
{
    public static int Total { get; private set; }

    public int Id { get; }
    public string Title { get; }
    public string Reader { get; private set; } = "";
    public bool IsAvailable => Reader == "";

    public LibraryBook(string title)
    {
        Total++;
        Id = Total;
        Title = title;
    }

    public bool Lend(string reader)
    {
        if (!IsAvailable)
        {
            return false;
        }
        Reader = reader;
        return true;
    }

    public void Return()
    {
        Reader = "";
    }

    public string Describe() => IsAvailable
        ? $"#{Id} {Title}: на полиці"
        : $"#{Id} {Title}: у читача {Reader}";
}
