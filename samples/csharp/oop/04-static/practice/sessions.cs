Session a = new Session("Олена");
Session b = new Session("Тарас");
Console.WriteLine($"активних сеансів: {Session.ActiveCount()}");

try
{
    new Session("Ірина");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}

a.Close();
Console.WriteLine($"після Close: {Session.ActiveCount()}");
Session c = new Session("Ірина");
Console.WriteLine($"ще раз: {c.Describe()}, активних {Session.ActiveCount()}");

class Session
{
    private const int MaxActive = 2;
    private static int _active;
    private readonly string _user;
    private bool _closed;

    public Session(string user)
    {
        if (_active >= MaxActive)
        {
            throw new InvalidOperationException($"досягнуто ліміту {MaxActive} сеансів");
        }
        _active++;
        _user = user;
    }

    public void Close()
    {
        if (_closed)
        {
            return;
        }
        _closed = true;
        _active--;
    }

    public string Describe() => $"сеанс {_user}";

    public static int ActiveCount() => _active;
}
