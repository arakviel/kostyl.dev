// Є Count та індексатор з int — компілятор сам підтримує ^
Journal journal = new Journal();
journal.Add("відкрито зміну");
journal.Add("продано 3 квитки");
journal.Add("зміну закрито");

Console.WriteLine($"journal[0]  = {journal[0]}");
Console.WriteLine($"journal[^1] = {journal[^1]}");
Console.WriteLine($"journal[^2] = {journal[^2]}");

class Journal
{
    private readonly List<string> _entries = [];

    public int Count => _entries.Count;

    public string this[int index] => _entries[index];

    public void Add(string entry)
    {
        _entries.Add(entry);
    }
}
