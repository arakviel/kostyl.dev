// Диспетчер: збій одного отримувача не зупиняє решту
Dispatcher dispatcher = new Dispatcher();
Mailbox mailbox = new Mailbox("olena");

dispatcher.Subscribe(Receivers.Screen);
dispatcher.Subscribe(Receivers.Broken);
dispatcher.Subscribe(mailbox.Store);

Console.WriteLine($"збоїв: {dispatcher.Send("перше")}");

dispatcher.Unsubscribe(Receivers.Broken);
dispatcher.Unsubscribe(Receivers.Screen);

Console.WriteLine($"збоїв: {dispatcher.Send("друге")}");
Console.WriteLine($"у скриньці {mailbox.Owner}: {mailbox.Count}");

class Dispatcher
{
    private Action<string>? _receivers;

    public void Subscribe(Action<string> receiver) => _receivers += receiver;

    public void Unsubscribe(Action<string> receiver) => _receivers -= receiver;

    public int Send(string message)
    {
        int failures = 0;

        foreach (Action<string> receiver in Delegate.EnumerateInvocationList(_receivers))
        {
            try
            {
                receiver(message);
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine($"помилка: {error.Message}");
                failures++;
            }
        }

        return failures;
    }
}

class Mailbox
{
    public Mailbox(string owner) => Owner = owner;

    public string Owner { get; }

    public int Count { get; private set; }

    public void Store(string message) => Count++;
}

static class Receivers
{
    public static void Screen(string message) => Console.WriteLine($"екран: {message}");

    public static void Broken(string message) => throw new InvalidOperationException("принтер вимкнений");
}
