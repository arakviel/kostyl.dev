Repository<Book> books = new Repository<Book>();
books.Add(new Book { Title = "Тигролови" });
books.Add(new Book { Title = "Місто" });

Repository<Reader> readers = new Repository<Reader>();
readers.Add(new Reader { Name = "Олена" });

Console.WriteLine(books.Find(2)?.Title ?? "немає");
Console.WriteLine(books.Remove(1));
Console.WriteLine(books.Remove(1));
Console.WriteLine(books.Find(1)?.Title ?? "немає");
Console.WriteLine($"книг: {books.Count}, читачів: {readers.Count}, id читача: {readers.Find(1)?.Id}");

interface IEntity
{
    int Id { get; set; }
}

class Repository<T> where T : class, IEntity
{
    private readonly Dictionary<int, T> _items = [];
    private int _nextId = 1;

    public int Count => _items.Count;

    public void Add(T item)
    {
        item.Id = _nextId++;
        _items[item.Id] = item;
    }

    public T? Find(int id) => _items.TryGetValue(id, out T? item) ? item : null;

    public bool Remove(int id) => _items.Remove(id);
}

class Book : IEntity
{
    public int Id { get; set; }

    public required string Title { get; init; }
}

class Reader : IEntity
{
    public int Id { get; set; }

    public required string Name { get; init; }
}
