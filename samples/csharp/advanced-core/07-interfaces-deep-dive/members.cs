// Що ще може бути в інтерфейсі: статичні, private та sealed члени
ITicket first = ITicket.Create();
ITicket second = ITicket.Create();

first.Print();
second.Print();
Console.WriteLine($"видано квитків: {ITicket.Issued}");

interface ITicket
{
    private static int _issued;

    static int Issued => _issued;

    static ITicket Create() => new Ticket(++_issued);

    int Number { get; }

    sealed string Code => $"T-{Number:D3}";

    void Print() => Console.WriteLine(Format());

    private string Format() => $"квиток {Code}";
}

class Ticket : ITicket
{
    public Ticket(int number) => Number = number;

    public int Number { get; }
}
