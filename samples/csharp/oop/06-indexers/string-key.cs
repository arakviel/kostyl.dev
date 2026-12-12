// Індексом може бути не лише число: телефонна книга з пошуком за іменем
PhoneBook book = new PhoneBook();
book["Олена"] = "067-111-22-33";
book["Тарас"] = "050-444-55-66";
book["Олена"] = "063-777-88-99";

Console.WriteLine($"Олена: {book["Олена"]}");
Console.WriteLine($"Тарас: {book["Тарас"]}");
Console.WriteLine($"Ірина: {book["Ірина"]}");
Console.WriteLine($"записів: {book.Count}");

class PhoneBook
{
    private readonly Dictionary<string, string> _phones = [];

    public int Count => _phones.Count;

    public string this[string name]
    {
        get
        {
            if (_phones.TryGetValue(name, out string? phone))
            {
                return phone;
            }
            return "номера немає";
        }
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _phones[name] = value;
        }
    }
}
