// CS9035: required-властивість не задана в ініціалізаторі
Book book = new Book { Year = 1840 };
Console.WriteLine(book.Year);

class Book
{
    public required string Title { get; init; }
    public int Year { get; init; }
}
