// Свій ToString і приховування поля в готовому
using System.Text;

Console.WriteLine(new Account("olena", "qwerty123"));
Console.WriteLine(new Track("Дощ", 215));

sealed record Account(string Login, string Password)
{
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append($"Login = {Login}, Password = ***");
        return true;
    }
}

record Track(string Title, int Seconds)
{
    public override string ToString() => $"«{Title}», {Seconds} с";
}
