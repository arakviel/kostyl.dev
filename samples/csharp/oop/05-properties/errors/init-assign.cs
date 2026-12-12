// CS8852: після ініціалізатора init-властивість змінити не можна
Book book = new Book { Title = "Кобзар" };
book.Title = "Інша назва";

class Book
{
    public string Title { get; init; } = "";
}
