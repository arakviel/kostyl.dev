// Генератор повідомляє про власну помилку GEN001
using Generators;

Console.WriteLine(new Book());

[AutoToString]
public class Book
{
    public string Title { get; set; } = "";
}
