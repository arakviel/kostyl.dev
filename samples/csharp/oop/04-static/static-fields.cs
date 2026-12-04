// static-поле одне на весь тип, поле екземпляра — своє в кожного об'єкта
Ticket first = new Ticket("Київ");
Ticket second = new Ticket("Львів");
Ticket third = new Ticket("Одеса");

Console.WriteLine(first.Describe());
Console.WriteLine(second.Describe());
Console.WriteLine(third.Describe());
Console.WriteLine($"створено квитків: {Ticket.CreatedCount()}");

class Ticket
{
    private static int _created;       // одне на весь клас
    private int _number;               // своє в кожного квитка
    private string _city;

    public Ticket(string city)
    {
        _created++;
        _number = _created;
        _city = city;
    }

    public string Describe() => $"№{_number}, {_city}";

    public static int CreatedCount() => _created;
}
