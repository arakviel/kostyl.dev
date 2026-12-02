#:property PublishAot=false

// Із чого складається ex.ToString(): тип, повідомлення, стек; для вкладених — InnerException
try
{
    Config.Load("80x");
}
catch (Exception ex)
{
    string text = ex.ToString();
    // шлях до файла залежить від машини, тому його прибираємо
    foreach (string line in text.Split('\n'))
    {
        int at = line.IndexOf(" in /", StringComparison.Ordinal);
        Console.WriteLine(at >= 0 ? line[..at].TrimEnd('\r') : line.TrimEnd('\r'));
    }
}

static class Config
{
    public static int Load(string port)
    {
        try
        {
            return Parse(port);
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException($"невірний порт '{port}'", ex);
        }
    }

    static int Parse(string text) => int.Parse(text);
}
