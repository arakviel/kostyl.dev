// Рівень 1. Звіт за авторами
List<Book> books =
[
    new("Захар Беркут", "Франко", 1883),
    new("Тигролови", "Багряний", 1944),
    new("Перехресні стежки", "Франко", 1900),
    new("Сад Гетсиманський", "Багряний", 1950),
    new("Місто", "Підмогильний", 1928),
    new("Борислав сміється", "Франко", 1882)
];

var report = books
    .GroupBy(b => b.Author)
    .OrderByDescending(g => g.Count())
    .ThenBy(g => g.Key);

foreach (var group in report)
{
    Console.WriteLine($"{group.Key} ({group.Count()}), {group.Min(b => b.Year)}–{group.Max(b => b.Year)}");

    foreach (Book book in group.OrderBy(b => b.Year))
    {
        Console.WriteLine($"  {book.Year} {book.Title}");
    }
}

record Book(string Title, string Author, int Year);
