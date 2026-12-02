// Початкові значення полів: рядкові поля з = ""
Book dune = new Book();
dune.title = "Дюна";
dune.author = "Френк Герберт";
dune.pages = 688;
dune.year = 1965;

Console.WriteLine($"{dune.author}, «{dune.title}», {dune.year}, {dune.pages} с.");

Book small = new Book();
small.title = "Маленький принц";
small.author = "Антуан де Сент-Екзюпері";
small.pages = 96;
small.year = 1943;

Console.WriteLine($"{small.author}, «{small.title}», {small.year}, {small.pages} с.");

class Book
{
    public string title = "";
    public string author = "";
    public int pages;
    public int year;
}
