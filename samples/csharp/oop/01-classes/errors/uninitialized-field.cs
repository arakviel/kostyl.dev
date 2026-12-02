// CS8618: поле string без значення в non-nullable контексті
Book b = new Book();
Console.WriteLine(b.pages);

class Book
{
    public string title;
    public int pages;
}
