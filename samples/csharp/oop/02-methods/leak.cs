// Метод, що повертає private-колекцію, віддає зовнішньому коду посилання на внутрішній стан
Journal journal = new Journal();
journal.Add("перший запис");
journal.Add("другий запис");

List<string> leaked = journal.GetEntriesUnsafe();
leaked.Clear();                         // зовнішній код очистив private-поле
Console.WriteLine($"після Clear через небезпечний метод: записів {journal.Count()}");

journal.Add("третій запис");
List<string> copy = journal.GetEntries();
copy.Clear();                           // очищується лише копія
Console.WriteLine($"після Clear копії: записів {journal.Count()}");

class Journal
{
    private List<string> _entries = [];

    public void Add(string text)
    {
        _entries.Add(text);
    }

    public int Count() => _entries.Count;

    public List<string> GetEntriesUnsafe()
    {
        return _entries;                          // те саме посилання
    }

    public List<string> GetEntries()
    {
        return new List<string>(_entries);        // незалежна копія
    }
}
