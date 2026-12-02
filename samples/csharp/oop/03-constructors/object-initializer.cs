// Ініціалізатор об'єкта: після виклику конструктора присвоює значення відкритим полям
ServerOptions defaults = new ServerOptions();
Console.WriteLine(defaults.Describe());

ServerOptions custom = new ServerOptions
{
    host = "example.com",
    port = 8443,
    useTls = true,
};
Console.WriteLine(custom.Describe());

// конструктор з аргументами можна поєднати з ініціалізатором
ServerOptions named = new ServerOptions("backup") { port = 2222 };
Console.WriteLine(named.Describe());

class ServerOptions
{
    public string name = "main";
    public string host = "localhost";
    public int port = 80;
    public bool useTls;

    public ServerOptions()
    {
        Console.WriteLine($"  конструктор: host = {host}, port = {port}");
    }

    public ServerOptions(string name) : this()
    {
        this.name = name;
    }

    public string Describe()
    {
        return $"{name}: {(useTls ? "https" : "http")}://{host}:{port}";
    }
}
