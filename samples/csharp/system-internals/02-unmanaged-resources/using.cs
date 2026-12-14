// using викликає Dispose на виході з блоку, навіть коли там виняток
try
{
    using (Connection connection = new("база"))
    {
        connection.Execute("SELECT 1");
        connection.Execute("");
        connection.Execute("SELECT 2");
    }
}
catch (ArgumentException ex)
{
    Console.WriteLine($"помилка: {ex.ParamName}");
}

class Connection : IDisposable
{
    private readonly string _name;

    public Connection(string name)
    {
        _name = name;
        Console.WriteLine($"відкрито: {name}");
    }

    public void Execute(string query)
    {
        ArgumentException.ThrowIfNullOrEmpty(query);
        Console.WriteLine($"запит: {query}");
    }

    public void Dispose() => Console.WriteLine($"закрито: {_name}");
}
