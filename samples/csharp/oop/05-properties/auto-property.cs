// Автовластивості: поле для даних створює компілятор
Book book = new Book();
Console.WriteLine($"'{book.Title}', сторінок: {book.Pages}, прочитана: {book.IsRead}");

book.Title = "Кобзар";
book.Pages = 704;
book.IsRead = true;
Console.WriteLine($"'{book.Title}', сторінок: {book.Pages}, прочитана: {book.IsRead}");

class Book
{
    public string Title { get; set; } = "без назви";
    public int Pages { get; set; }
    public bool IsRead { get; set; }
}
