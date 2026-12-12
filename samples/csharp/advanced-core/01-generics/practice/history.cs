History<string> pages = new History<string>();
pages.Visit("головна");
pages.Visit("каталог");
pages.Visit("кошик");

while (pages.TryBack(out string? page))
{
    Console.WriteLine($"назад: {page}");
}

History<int> levels = new History<int>();
levels.Visit(3);
bool first = levels.TryBack(out int level);
Console.WriteLine($"{first} {level}");
bool second = levels.TryBack(out level);
Console.WriteLine($"{second} {level}");

class History<T>
{
    private readonly List<T> _visited = [];

    public void Visit(T item) => _visited.Add(item);

    public bool TryBack(out T? item)
    {
        if (_visited.Count == 0)
        {
            item = default;
            return false;
        }

        item = _visited[^1];
        _visited.RemoveAt(_visited.Count - 1);
        return true;
    }
}
