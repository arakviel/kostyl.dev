// Практичне завдання 1: два namespace бібліотеки
using Library.Catalog;
using Library.Members;

Book book = new Book("Кобзар");
Reader reader = new Reader("Олена");
reader.Take(book);
Console.WriteLine(reader.Describe());
Console.WriteLine(typeof(Book).FullName);

namespace Library.Catalog
{
    class Book
    {
        public string Title { get; }

        public Book(string title) => Title = title;
    }
}

namespace Library.Members
{
    class Reader
    {
        private readonly List<string> _titles = [];

        public string Name { get; }

        public Reader(string name) => Name = name;

        public void Take(Book book) => _titles.Add(book.Title);

        public string Describe() => $"{Name}: {string.Join(", ", _titles)}";
    }
}
