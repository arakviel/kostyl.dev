// null: посилання, яке нікуди не вказує
Book? book = null;
Console.WriteLine($"book is null: {book is null}");

try
{
    Console.WriteLine(book!.title.Length);
}
catch (NullReferenceException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}

Console.WriteLine($"book?.title = {book?.title ?? "(немає)"}");

book = new Book();
Console.WriteLine($"book?.title після new = «{book?.title}» (довжина {book?.title.Length})");

Book[] shelf = new Book[3];
Console.WriteLine($"масив з 3 книг: shelf[0] is null = {shelf[0] is null}");
shelf[0] = new Book();
int filled = 0;
foreach (Book b in shelf)
{
    if (b is not null)
    {
        filled++;
    }
}
Console.WriteLine($"заповнених: {filled} з {shelf.Length}");

class Book
{
    public string title = "";
}
