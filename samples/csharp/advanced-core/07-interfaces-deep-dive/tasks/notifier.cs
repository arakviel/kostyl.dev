// Нові можливості інтерфейсу без правки всіх реалізацій
INotifier[] notifiers = [new EmailNotifier(), new SmsNotifier()];

foreach (INotifier notifier in notifiers)
{
    notifier.SendAll(["збори о 10", "звіт готовий"]);
    notifier.SendUrgent("сервер не відповідає");
}

interface INotifier
{
    void Send(string message);

    void SendAll(string[] messages)
    {
        foreach (string message in messages)
        {
            Send(message);
        }
    }

    void SendUrgent(string message) => Send($"ТЕРМІНОВО: {message}");
}

class EmailNotifier : INotifier
{
    public void Send(string message) => Console.WriteLine($"email: {message}");
}

class SmsNotifier : INotifier
{
    public void Send(string message) => Console.WriteLine($"sms: {message}");

    public void SendUrgent(string message)
    {
        Send($"!!! {message}");
        Send("!!! повтор");
    }
}
