// Виняток із finally замінює той, що вже піднімається по стеку
try
{
    try
    {
        throw new InvalidOperationException("дані не збережено");
    }
    finally
    {
        Close();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
    Console.WriteLine($"InnerException: {ex.InnerException?.Message ?? "немає"}");
}

static void Close() => throw new IOException("файл не закрито");
