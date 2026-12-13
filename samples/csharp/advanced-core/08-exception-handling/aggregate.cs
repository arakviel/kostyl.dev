// Кілька помилок в одному винятку
string[] rows = ["12", "x", "7", "99999999999"];

try
{
    Console.WriteLine(Total(rows));
}
catch (AggregateException ex)
{
    Console.WriteLine($"помилок: {ex.InnerExceptions.Count}");

    foreach (Exception inner in ex.InnerExceptions)
    {
        Console.WriteLine($"  {inner.Message} ({inner.InnerException!.GetType().Name})");
    }
}

static int Total(string[] rows)
{
    int total = 0;
    List<Exception> errors = [];

    for (int i = 0; i < rows.Length; i++)
    {
        try
        {
            total += int.Parse(rows[i]);
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            errors.Add(new FormatException($"рядок {i + 1}: '{rows[i]}'", ex));
        }
    }

    if (errors.Count > 0)
    {
        throw new AggregateException("не всі рядки прочитано", errors);
    }

    return total;
}
