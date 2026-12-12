// Сповіщення: Send один для всіх, а канал і текст визначає похідний клас
Notification[] queue =
[
    new Notification("Олена", "Пару перенесено на 10:00"),
    new EmailNotification("ira@example.com", "Оцінки виставлено у журнал", "Журнал"),
    new SmsNotification("+380501112233", "Ваш код підтвердження: 4821. Не повідомляйте його нікому."),
];

foreach (Notification notification in queue)
{
    notification.Send();
}

class Notification
{
    public string Recipient { get; }

    public string Text { get; }

    public Notification(string recipient, string text)
    {
        Recipient = recipient;
        Text = text;
    }

    public virtual string Channel => "застосунок";

    public virtual string Format() => Text;

    public void Send() => Console.WriteLine($"[{Channel}] {Recipient}: {Format()}");
}

class EmailNotification : Notification
{
    private readonly string _subject;

    public EmailNotification(string recipient, string text, string subject) : base(recipient, text) =>
        _subject = subject;

    public override string Channel => "email";

    public override string Format() => $"тема «{_subject}». {base.Format()}";
}

class SmsNotification : Notification
{
    private const int Limit = 36;

    public SmsNotification(string recipient, string text) : base(recipient, text) { }

    public override string Channel => "sms";

    public override string Format() => Text.Length <= Limit ? Text : Text[..Limit] + "…";
}
