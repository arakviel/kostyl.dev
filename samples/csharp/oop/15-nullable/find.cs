// Тип результату каже, чи може пошук нічого не знайти
PhoneBook book = new PhoneBook();
book.Add(new Contact("Олена", "+380501112233"));

Contact? found = book.Find("Марко");
Console.WriteLine(found?.Phone ?? "Марка в книзі немає");

try
{
    Console.WriteLine(book.Get("Олена").Phone);
    Console.WriteLine(book.Get("Марко").Phone);
}
catch (KeyNotFoundException error)
{
    Console.WriteLine(error.Message);
}

class PhoneBook
{
    private readonly List<Contact> _contacts = [];

    public void Add(Contact contact) => _contacts.Add(contact);

    public Contact? Find(string name)
    {
        foreach (Contact contact in _contacts)
        {
            if (contact.Name == name)
            {
                return contact;
            }
        }

        return null;
    }

    public Contact Get(string name) => Find(name) ?? throw new KeyNotFoundException($"Контакту «{name}» немає");
}

class Contact
{
    public Contact(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }

    public string Name { get; }

    public string Phone { get; }
}
