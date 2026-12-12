// Методи List<T>, які отримують правило як делегат
List<Book> books =
[
    new Book("Місто", 1928, 320),
    new Book("Тигролови", 1944, 256),
    new Book("Тіні забутих предків", 1911, 128)
];

Console.WriteLine(books.Find(Rules.IsShort)?.Title);
Console.WriteLine(books.FindAll(Rules.BeforeThirties).Count);
Console.WriteLine(books.Exists(Rules.IsShort));
Console.WriteLine(books.TrueForAll(Rules.IsShort));

books.Sort(Rules.ByYear);
books.ForEach(Rules.Print);

List<string> titles = books.ConvertAll(Rules.TitleOf);
Console.WriteLine(string.Join("; ", titles));

Console.WriteLine($"прибрано: {books.RemoveAll(Rules.IsShort)}, лишилося: {books.Count}");

record Book(string Title, int Year, int Pages);

static class Rules
{
    public static bool IsShort(Book book) => book.Pages < 200;

    public static bool BeforeThirties(Book book) => book.Year < 1930;

    public static int ByYear(Book left, Book right) => left.Year.CompareTo(right.Year);

    public static void Print(Book book) => Console.WriteLine($"  {book.Year} {book.Title}");

    public static string TitleOf(Book book) => book.Title;
}
