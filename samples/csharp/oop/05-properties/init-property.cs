// init дозволяє записати властивість в ініціалізаторі, але не після нього
Book first = new Book { Title = "Кобзар", Author = "Тарас Шевченко", Year = 1840 };
Book second = new Book { Title = "Лісова пісня" };

Console.WriteLine($"{first.Title} | {first.Author} | {first.Year}");
Console.WriteLine($"{second.Title} | {second.Author} | {second.Year}");

class Book
{
    public required string Title { get; init; }
    public string Author { get; init; } = "автора не вказано";
    public int Year { get; init; }
}
