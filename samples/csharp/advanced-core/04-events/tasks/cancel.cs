// Перевірка перед додаванням: підписник скасовує зайве
using System.ComponentModel;

GuestList guests = new GuestList();
guests.Adding += Rules.NoDuplicates;

guests.Add("Олена");
guests.Add("Павло");
guests.Add("Олена");

Console.WriteLine($"гостей: {guests.Count}");

class AddingEventArgs : CancelEventArgs
{
    public AddingEventArgs(string name) => Name = name;

    public string Name { get; }
}

class GuestList
{
    private readonly List<string> _names = new List<string>();

    public int Count => _names.Count;

    public bool Contains(string name) => _names.Contains(name);

    public event EventHandler<AddingEventArgs>? Adding;

    public void Add(string name)
    {
        AddingEventArgs e = new AddingEventArgs(name);
        Adding?.Invoke(this, e);

        if (!e.Cancel)
        {
            _names.Add(name);
        }
    }
}

static class Rules
{
    public static void NoDuplicates(object? sender, AddingEventArgs e)
    {
        if (sender is GuestList list && list.Contains(e.Name))
        {
            Console.WriteLine($"повтор: {e.Name}");
            e.Cancel = true;
        }
    }
}
