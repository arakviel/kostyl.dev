// Індексатор можна заповнити в ініціалізаторі об'єкта
PhoneBook book = new PhoneBook
{
    ["Олена"] = "067-111-22-33",
    ["Тарас"] = "050-444-55-66",
};

Console.WriteLine($"Олена: {book["Олена"]}, записів: {book.Count}");

class PhoneBook
{
    private readonly Dictionary<string, string> _phones = [];

    public int Count => _phones.Count;

    public string this[string name]
    {
        get => _phones[name];
        set => _phones[name] = value;
    }
}
