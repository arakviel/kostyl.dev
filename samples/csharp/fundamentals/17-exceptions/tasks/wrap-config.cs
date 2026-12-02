// Розв'язок «Спробуйте: обгорнути виняток»: зовнішній виняток містить контекст, внутрішній — причину
string[] settings = ["port=8080", "port=80x", "timeout"];

foreach (string setting in settings)
{
    try
    {
        Console.WriteLine($"{setting} -> {ReadValue(setting)}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"{setting} -> {ex.Message}");
        if (ex.InnerException is not null)
        {
            Console.WriteLine($"   причина: {ex.InnerException.GetType().Name}");
        }
    }
}

static int ReadValue(string setting)
{
    try
    {
        string text = setting.Split('=')[1];
        return int.Parse(text);
    }
    catch (Exception ex) when (ex is FormatException or IndexOutOfRangeException)
    {
        throw new InvalidOperationException($"налаштування '{setting}' неправильне", ex);
    }
}
