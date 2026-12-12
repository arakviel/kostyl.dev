// Практичне завдання 1: група студентів
Group group = new Group();
group.Add("Олена");
group.Add("Тарас");
group.Add("Ірина");

Console.WriteLine($"перший: {group[0]}, останній: {group[^1]}");
Console.WriteLine($"номер Тараса: {group["Тарас"]}");
Console.WriteLine($"номер Андрія: {group["Андрій"]}");

group[1] = "Тимофій";
Console.WriteLine($"другий: {group[1]}, усього: {group.Count}");

class Group
{
    private readonly List<string> _names = [];

    public int Count => _names.Count;

    public void Add(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _names.Add(name);
    }

    public string this[int number]
    {
        get => _names[number];
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _names[number] = value;
        }
    }

    public int this[string name] => _names.IndexOf(name);
}
