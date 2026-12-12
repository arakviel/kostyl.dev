// += створює новий делегат, а не змінює наявний
Notify first = Channels.Email;
Notify copy = first;

first += Channels.Sms;

Console.WriteLine($"first: {first.GetInvocationList().Length}, copy: {copy.GetInvocationList().Length}");
Console.WriteLine($"той самий об'єкт: {ReferenceEquals(first, copy)}");

delegate void Notify(string message);

static class Channels
{
    public static void Email(string message) => Console.WriteLine($"пошта: {message}");

    public static void Sms(string message) => Console.WriteLine($"sms: {message}");
}
