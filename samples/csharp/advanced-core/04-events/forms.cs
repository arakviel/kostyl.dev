// Форми оголошення подій і підписки на них
Log log = new Log();
Door door = new Door();
Door? missing = null;

Door.Created += Log.Created;
door.Knocked += Log.Knock;
door.Entered += log.Guest;
door.Opened += Log.Opened;
door.Opened += Log.Opened;
missing?.Opened += Log.Opened;

door.Open("Олена");
Door second = new Door();

door.Opened -= Log.Opened;
door.Opened -= Log.Silent; // не був підписаний
door.Open("Павло");

Console.WriteLine($"гостей: {log.Guests}");

class Door
{
    public Door() => Created?.Invoke(null, EventArgs.Empty);

    public static event EventHandler? Created;

    public event Action<int>? Knocked;

    public event EventHandler<string>? Entered;

    public event EventHandler? Opened;

    public void Open(string guest)
    {
        Knocked?.Invoke(3);
        Entered?.Invoke(this, guest);
        Opened?.Invoke(this, EventArgs.Empty);
    }
}

class Log
{
    public int Guests { get; private set; }

    public void Guest(object? sender, string name)
    {
        Guests++;
        Console.WriteLine($"гість: {name}");
    }

    public static void Created(object? sender, EventArgs e) => Console.WriteLine("створено двері");

    public static void Knock(int times) => Console.WriteLine($"стук: {times}");

    public static void Opened(object? sender, EventArgs e) => Console.WriteLine("двері відчинено");

    public static void Silent(object? sender, EventArgs e) => Console.WriteLine("тиша");
}
