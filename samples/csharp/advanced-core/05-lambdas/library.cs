// Правила для списку там, де вони потрібні
List<Book> books =
[
    new Book("Місто", 1928, 320),
    new Book("Тигролови", 1944, 256),
    new Book("Тіні забутих предків", 1911, 128)
];

int maxPages = 300;

Console.WriteLine(books.Find(book => book.Pages < 200)?.Title);
Console.WriteLine(books.FindAll(book => book.Pages < maxPages).Count);
Console.WriteLine(books.Exists(book => book.Year > 1940));

books.Sort((left, right) => left.Year.CompareTo(right.Year));
books.ForEach(book => Console.WriteLine($"  {book.Year} {book.Title}"));

List<string> titles = books.ConvertAll(book => book.Title.ToUpperInvariant());
Console.WriteLine(string.Join("; ", titles));

record Book(string Title, int Year, int Pages);
