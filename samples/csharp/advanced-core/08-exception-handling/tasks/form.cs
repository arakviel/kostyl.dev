// Перевіряємо всі поля, а не лише перше хибне
try
{
    Validate("", -3);
}
catch (AggregateException ex)
{
    foreach (Exception inner in ex.InnerExceptions)
    {
        Console.WriteLine(inner.Message);
    }
}

static void Validate(string name, int age)
{
    List<Exception> errors = [];

    if (name.Length == 0)
    {
        errors.Add(new ArgumentException("ім'я порожнє"));
    }

    if (age < 0)
    {
        errors.Add(new ArgumentException("вік від'ємний"));
    }

    if (errors.Count > 0)
    {
        throw new AggregateException(errors);
    }
}
