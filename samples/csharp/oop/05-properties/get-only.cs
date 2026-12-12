// Властивість лише з get записується тільки в конструкторі
Ticket ticket = new Ticket(17, "Київ");
Console.WriteLine($"квиток №{ticket.Number} до міста {ticket.City}");

class Ticket
{
    public int Number { get; }
    public string City { get; }

    public Ticket(int number, string city)
    {
        Number = number;
        City = city;
    }
}
