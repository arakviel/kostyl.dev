// Тип без ? не захищає під час роботи: дані ззовні перевіряють
string?[] inputs = ["Ірина", null, "   "];

foreach (string? input in inputs)
{
    try
    {
        Account account = new Account(input!);
        Console.WriteLine($"створено: {account.Owner}");
    }
    catch (ArgumentException error)
    {
        Console.WriteLine($"{error.GetType().Name}: {error.Message}");
    }
}

class Account
{
    public Account(string owner)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        Owner = owner;
    }

    public string Owner { get; }
}
