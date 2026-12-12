// Обов'язкові дані мають тип без ?, необов'язкові — з ?
Contact olena = new Contact("Олена") { Phone = "+380501112233" };
Contact petro = new Contact("Петро") { Emergency = olena };

Print(olena);
Print(petro);

void Print(Contact contact)
{
    string phone = contact.Phone ?? "немає";
    string emergency = contact.Emergency?.Name ?? "не вказано";
    Console.WriteLine($"{contact.Name}: телефон {phone}, екстрений контакт {emergency}");
}

class Contact
{
    public Contact(string name) => Name = name;

    public string Name { get; }

    public string? Phone { get; init; }

    public Contact? Emergency { get; init; }
}
