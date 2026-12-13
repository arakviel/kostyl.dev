// Рівень 3. Імпорт, який повідомляє про всі хибні рядки
string[] lines = ["чай;5", "молоко", "кава;3", "сіль;багато"];

try
{
    Import(lines);
}
catch (AggregateException ex)
{
    Console.WriteLine($"помилок: {ex.InnerExceptions.Count}");

    foreach (Exception inner in ex.InnerExceptions)
    {
        if (inner is ImportException error)
        {
            Console.WriteLine($"рядок {error.Line}: {error.Message}");
        }
    }
}

static void Import(string[] lines)
{
    List<Exception> errors = [];

    for (int i = 0; i < lines.Length; i++)
    {
        try
        {
            ImportLine(lines[i], i + 1);
        }
        catch (ImportException ex)
        {
            errors.Add(ex);
        }
    }

    if (errors.Count > 0)
    {
        throw new AggregateException("імпорт неповний", errors);
    }
}

static void ImportLine(string text, int line)
{
    string[] parts = text.Split(';');

    if (parts.Length != 2)
    {
        throw new ImportException(line, "немає роздільника");
    }

    try
    {
        int count = int.Parse(parts[1]);
        Console.WriteLine($"прочитано: {parts[0]} {count}");
    }
    catch (FormatException ex)
    {
        throw new ImportException(line, $"кількість '{parts[1]}' не число", ex);
    }
}

class ImportException : Exception
{
    public ImportException(int line, string message, Exception? inner = null)
        : base(message, inner) => Line = line;

    public int Line { get; }
}
