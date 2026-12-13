// Перелік може мати значення без імені
Role[] roles = [Role.Reader, Role.Admin, (Role)7];

foreach (Role role in roles)
{
    try
    {
        Console.WriteLine(Rights(role));
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"помилка: {ex.ParamName} = {ex.ActualValue}");
    }
}

static string Rights(Role role) => role switch
{
    Role.Reader => "читання",
    Role.Editor => "читання й запис",
    Role.Admin => "усе",
    _ => throw new ArgumentOutOfRangeException(nameof(role), role, "невідома роль")
};

enum Role { Reader, Editor, Admin }
