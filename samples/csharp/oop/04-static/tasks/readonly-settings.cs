Server server = new Server("main", 8080);
Console.WriteLine(server.Describe());

try
{
    new Server("", 80);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.ParamName}");
}

try
{
    new Server("backup", 70000);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.ParamName} = {ex.ActualValue}");
}

class Server
{
    private const int MaxPort = 65535;
    private static readonly string Scheme = "https";
    private readonly string _name;
    private readonly int _port;

    public Server(string name, int port)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(port, MaxPort);
        _name = name;
        _port = port;
    }

    public string Describe() => $"{_name}: {Scheme}://localhost:{_port}";
}
