// Рівень 1. Виняток, який знає поле з помилкою
Register("anna", 20);
Register("yo", 30);
Register("petro", 12);

static void Register(string login, int age)
{
    try
    {
        Validate(login, age);
        Console.WriteLine($"{login}: зареєстровано");
    }
    catch (FieldException ex)
    {
        Console.WriteLine($"{ex.Field}: {ex.Message}");
    }
}

static void Validate(string login, int age)
{
    if (login.Length < 3)
    {
        throw new FieldException("login", "потрібно щонайменше 3 символи");
    }

    if (age < 16 || age > 99)
    {
        throw new FieldException("age", "дозволено від 16 до 99");
    }
}

class FieldException : Exception
{
    public FieldException(string field, string message) : base(message) => Field = field;

    public string Field { get; }
}
