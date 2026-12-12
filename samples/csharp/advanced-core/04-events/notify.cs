// Подія в інтерфейсі: INotifyPropertyChanged
using System.ComponentModel;

Profile profile = new Profile();
Settings settings = new Settings();

Watcher.Watch(profile);
Watcher.Watch(settings);

profile.Name = "Олена";
profile.Name = "Олена";
settings.DarkTheme = true;

class Profile : INotifyPropertyChanged
{
    private string _name = "";

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        }
    }
}

class Settings : INotifyPropertyChanged
{
    private bool _darkTheme;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool DarkTheme
    {
        get => _darkTheme;
        set
        {
            if (_darkTheme != value)
            {
                _darkTheme = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DarkTheme)));
            }
        }
    }
}

static class Watcher
{
    public static void Watch(INotifyPropertyChanged source) => source.PropertyChanged += Print;

    private static void Print(object? sender, PropertyChangedEventArgs e) =>
        Console.WriteLine($"{sender?.GetType().Name}: змінено {e.PropertyName}");
}
