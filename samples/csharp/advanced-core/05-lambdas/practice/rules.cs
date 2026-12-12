// Правила, зібрані з менших правил
Predicate<string> longEnough = Rules.MinLength(8);
Predicate<string> hasDigit = Rules.Contains(char.IsDigit);
Predicate<string> noSpaces = Rules.Not(Rules.Contains(symbol => symbol == ' '));

Predicate<string> strong = Rules.All(longEnough, hasDigit, noSpaces);

foreach (string password in new[] { "kit", "Kostyl2026", "мій пароль 1" })
{
    Console.WriteLine($"{password,-13} {(strong(password) ? "прийнято" : "відхилено")}");
}

static class Rules
{
    public static Predicate<string> MinLength(int length) => text => text.Length >= length;

    public static Predicate<string> Contains(Predicate<char> symbol) => text =>
    {
        foreach (char c in text)
        {
            if (symbol(c))
            {
                return true;
            }
        }

        return false;
    };

    public static Predicate<string> Not(Predicate<string> rule) => text => !rule(text);

    public static Predicate<string> All(params Predicate<string>[] rules) => text =>
    {
        foreach (Predicate<string> rule in rules)
        {
            if (!rule(text))
            {
                return false;
            }
        }

        return true;
    };
}
