// Один делегат викликає кілька методів по черзі
Notify? notify = Channels.Email;
notify += Channels.Sms;
notify += Channels.Email;

notify?.Invoke("замовлення прийнято");
Console.WriteLine($"методів у списку: {notify?.GetInvocationList().Length}");

notify -= Channels.Email;
notify?.Invoke("замовлення відправлено");

notify -= Channels.Email;
notify -= Channels.Sms;
Console.WriteLine($"делегат порожній: {notify is null}");

notify?.Invoke("ніхто не почує");

delegate void Notify(string message);

static class Channels
{
    public static void Email(string message) => Console.WriteLine($"пошта: {message}");

    public static void Sms(string message) => Console.WriteLine($"sms: {message}");
}
