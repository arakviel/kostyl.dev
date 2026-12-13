// Рівень 3. LRU-кеш: витісняється той, до кого найдовше не зверталися
LruCache cache = new(3);

cache.Put("a", 1);
cache.Put("b", 2);
cache.Put("c", 3);
cache.Get("a");
cache.Put("d", 4);
cache.Get("b");
cache.Put("c", 30);
cache.Put("e", 5);
cache.Get("a");
cache.Print();

class LruCache
{
    private readonly int _capacity;
    private readonly LinkedList<(string Key, int Value)> _order = new();
    private readonly Dictionary<string, LinkedListNode<(string Key, int Value)>> _nodes = new();

    public LruCache(int capacity) => _capacity = capacity;

    public void Get(string key)
    {
        if (!_nodes.TryGetValue(key, out var node))
        {
            Console.WriteLine($"{key}: немає");
            return;
        }

        _order.Remove(node);
        _order.AddFirst(node);
        Console.WriteLine($"{key}: {node.Value.Value}");
    }

    public void Put(string key, int value)
    {
        if (_nodes.Remove(key, out var old))
        {
            _order.Remove(old);
        }
        else if (_nodes.Count == _capacity && _order.Last is { } last)
        {
            _order.RemoveLast();
            _nodes.Remove(last.Value.Key);
            Console.WriteLine($"витіснено {last.Value.Key}");
        }

        _nodes[key] = _order.AddFirst((key, value));
    }

    public void Print()
    {
        foreach (var (key, value) in _order)
        {
            Console.Write($"{key}={value} ");
        }

        Console.WriteLine();
    }
}
