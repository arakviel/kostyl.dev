string[] lines =
[
    "Олена;+380501112233",
    "Петро;+380671234567",
    "Олена;+380501112233",
    "Олена;+380931112233",
];

HashSet<Contact> contacts = [];

foreach (string line in lines)
{
    string[] parts = line.Split(';');
    Contact contact = new Contact(parts[0], parts[1]);

    Console.WriteLine(contacts.Add(contact) ? $"додано:  {contact}" : $"дублікат: {contact}");
}

Console.WriteLine($"унікальних: {contacts.Count}");

record Contact(string Name, string Phone);
