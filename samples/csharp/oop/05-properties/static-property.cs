// Static-властивість належить типу: спільний лічильник, який ззовні лише читають
Console.WriteLine($"створено: {Ticket.Created}");
Ticket first = new Ticket();
Ticket second = new Ticket();
Console.WriteLine($"номери: {first.Number} і {second.Number}");
Console.WriteLine($"створено: {Ticket.Created}");

class Ticket
{
    public static int Created { get; private set; }

    public int Number { get; }

    public Ticket()
    {
        Created++;
        Number = Created;
    }
}
