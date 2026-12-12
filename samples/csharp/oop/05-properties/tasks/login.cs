// Розв'язок «Спробуйте: логін»
User user = new User();
user.Login = "  Olena_K ";
Console.WriteLine($"[{user.Login}]");

try
{
    user.Login = "   ";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"відхилено: {ex.GetType().Name}");
}

Console.WriteLine($"[{user.Login}]");

class User
{
    public string Login
    {
        get;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = value.Trim().ToLowerInvariant();
        }
    } = "guest";
}
