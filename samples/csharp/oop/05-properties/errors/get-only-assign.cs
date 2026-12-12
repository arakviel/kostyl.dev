// CS0200: властивість без set не можна записати поза конструктором
Ticket ticket = new Ticket("Київ");
ticket.City = "Львів";

class Ticket
{
    public string City { get; }

    public Ticket(string city)
    {
        City = city;
    }
}
