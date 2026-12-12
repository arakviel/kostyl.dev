// Кімната чату: власні accessors, вихід учасників і стійкість до збоїв
ChatRoom room = new ChatRoom();
Member olena = new Member("Олена");
Member pavlo = new Member("Павло");

room.MessageSent += olena.Receive;
room.MessageSent += Bot.Receive;
room.MessageSent += pavlo.Receive;

room.Send("привіт");

room.MessageSent -= Bot.Receive;
room.MessageSent -= olena.Receive;
room.Send("хто тут?");

Console.WriteLine($"учасників: {room.Members}");

class ChatRoom
{
    private EventHandler<string>? _messageSent;

    public int Members => _messageSent?.GetInvocationList().Length ?? 0;

    public event EventHandler<string>? MessageSent
    {
        add
        {
            _messageSent += value;
            Console.WriteLine($"вхід, учасників: {Members}");
        }
        remove
        {
            _messageSent -= value;
            Console.WriteLine($"вихід, учасників: {Members}");
        }
    }

    public void Send(string text)
    {
        foreach (EventHandler<string> handler in Delegate.EnumerateInvocationList(_messageSent))
        {
            try
            {
                handler(this, text);
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine($"  збій: {error.Message}");
            }
        }
    }
}

class Member
{
    private readonly string _name;

    public Member(string name) => _name = name;

    public void Receive(object? sender, string text) => Console.WriteLine($"  {_name} бачить: {text}");
}

static class Bot
{
    public static void Receive(object? sender, string text) => throw new InvalidOperationException("бот не відповідає");
}
