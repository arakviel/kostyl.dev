// Перший клас: оголошення, new, доступ до полів через крапку
Book dune = new Book();
dune.pages = 688;
dune.year = 1965;

Console.WriteLine($"dune: {dune.year} р., {dune.pages} с.");

Book small = new Book();
small.pages = 96;
small.year = 1943;

Console.WriteLine($"small: {small.year} р., {small.pages} с.");

dune.pages = 700;           // змінюється поле лише одного об'єкта
Console.WriteLine($"dune.pages = {dune.pages}, small.pages = {small.pages}");

class Book
{
    public int pages;
    public int year;
}
