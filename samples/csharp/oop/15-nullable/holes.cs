// Три місця, де компілятор мовчить, а під час роботи буде NullReferenceException
try
{
    string[] names = new string[3];
    Console.WriteLine(names[0].Length);
}
catch (NullReferenceException)
{
    Console.WriteLine("новий масив рядків: NullReferenceException");
}

try
{
    Label label = default;
    Console.WriteLine(label.Text.Length);
}
catch (NullReferenceException)
{
    Console.WriteLine("default структури: NullReferenceException");
}

try
{
    Session session = new Session { User = "irina" };
    if (session.User is not null)
    {
        session.Close();
        Console.WriteLine(session.User.Length);
    }
}
catch (NullReferenceException)
{
    Console.WriteLine("метод між перевіркою і зверненням: NullReferenceException");
}

struct Label
{
    public string Text { get; set; }
}

class Session
{
    public string? User { get; set; }

    public void Close() => User = null;
}
