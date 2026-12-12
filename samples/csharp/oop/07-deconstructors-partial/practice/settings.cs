// Практичне завдання 3: «згенерована» частина з місцем для власного коду
Settings settings = new Settings();
settings.UserName = "olena";
settings.UserName = "olena";
settings.FontSize = 40;
Console.WriteLine($"{settings.UserName}, {settings.FontSize}, змін: {settings.Changes}");

// ця частина імітує код, який створює генератор: її не редагують
partial class Settings
{
    private string _userName = "";

    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName == value)
            {
                return;
            }
            _userName = value;
            OnChanged(nameof(UserName));
        }
    }

    public int FontSize
    {
        get;
        set
        {
            field = Limit(value);
            OnChanged(nameof(FontSize));
        }
    } = 14;

    private partial int Limit(int size);

    partial void OnChanged(string property);
}

// ця частина написана вручну
partial class Settings
{
    public int Changes { get; private set; }

    private partial int Limit(int size) => Math.Clamp(size, 8, 32);

    partial void OnChanged(string property)
    {
        Changes++;
        Console.WriteLine($"змінено {property}");
    }
}
