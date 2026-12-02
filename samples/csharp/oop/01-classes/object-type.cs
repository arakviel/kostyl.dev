// Тип об'єкта: GetType, is, ToString за замовчуванням, object
Book book = new Book();
Console.WriteLine($"GetType().Name     = {book.GetType().Name}");
Console.WriteLine($"GetType().FullName = {book.GetType().FullName}");
Console.WriteLine($"ToString()         = {book}");

object any = book;                         // будь-який об'єкт можна покласти в object
Console.WriteLine($"book is Book: {book is Book}, book is object: {book is object}");
Console.WriteLine($"any is Book: {any is Book}, ReferenceEquals(any, book): {ReferenceEquals(any, book)}");

object[] mix = [new Book(), "рядок", 42, new int[] { 1, 2 }, new Book()];
foreach (object item in mix)
{
    Console.WriteLine($"  {item.GetType().Name,-8} є Book: {item is Book}");
}

Console.WriteLine($"typeof(Book).BaseType = {typeof(Book).BaseType}");

class Book
{
    public string title = "";
}
