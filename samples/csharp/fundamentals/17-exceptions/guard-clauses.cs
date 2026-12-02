// Перевірки аргументів: статичні методи ThrowIf... замість ручних if + throw
Check(null, 20);
Check("", 20);
Check("Олена", -1);
Check("Олена", 200);
Console.WriteLine(Register("Олена", 20));

static string Register(string? name, int age)
{
    ArgumentException.ThrowIfNullOrEmpty(name);
    ArgumentOutOfRangeException.ThrowIfNegative(age);
    ArgumentOutOfRangeException.ThrowIfGreaterThan(age, 150);
    return $"{name}, {age}";
}

// Викликає Register і друкує тип та повідомлення винятку
static void Check(string? name, int age)
{
    try
    {
        Register(name, age);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"{ex.GetType().Name}: {ex.Message.ReplaceLineEndings(" | ")}");
    }
}
