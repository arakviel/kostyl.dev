// Правила перевірки пароля — список делегатів з назвами
(string Title, Predicate<string> Check)[] rules =
[
    ("не менше 8 символів", Password.IsLong),
    ("є цифра", Password.HasDigit),
    ("є велика літера", Password.HasUpper),
    ("без пробілів", Password.HasNoSpaces)
];

foreach (string password in new[] { "kit", "Kostyl2026", "мій Пароль1" })
{
    Console.WriteLine(password);
    int failed = 0;

    foreach ((string title, Predicate<string> check) in rules)
    {
        if (!check(password))
        {
            Console.WriteLine($"  порушено: {title}");
            failed++;
        }
    }

    if (failed == 0)
    {
        Console.WriteLine("  прийнято");
    }
}

static class Password
{
    public static bool IsLong(string text) => text.Length >= 8;

    public static bool HasDigit(string text)
    {
        foreach (char symbol in text)
        {
            if (char.IsDigit(symbol))
            {
                return true;
            }
        }

        return false;
    }

    public static bool HasUpper(string text)
    {
        foreach (char symbol in text)
        {
            if (char.IsUpper(symbol))
            {
                return true;
            }
        }

        return false;
    }

    public static bool HasNoSpaces(string text) => !text.Contains(' ');
}
