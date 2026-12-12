// Властивість без ? мусить отримати значення не пізніше кінця конструктора
Contact contact = new Contact();
Console.WriteLine(contact.Name.Length);

class Contact
{
    public string Name { get; set; }
}
