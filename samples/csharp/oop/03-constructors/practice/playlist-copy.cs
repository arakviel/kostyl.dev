// Практичне завдання 2: конструктор копіювання з глибокою копією
Playlist original = new Playlist("Ранок");
original.Add("Океан Ельзи");
original.Add("Антитіла");

Playlist backup = new Playlist(original);
original.Add("Бумбокс");
backup.Rename("Ранок (копія)");
backup.Add("Тартак");

Console.WriteLine(original.Describe());
Console.WriteLine(backup.Describe());

class Playlist
{
    private string _title;
    private List<string> _tracks = [];

    public Playlist(string title)
    {
        ArgumentException.ThrowIfNullOrEmpty(title);
        _title = title;
    }

    public Playlist(Playlist other) : this(other._title)
    {
        _tracks = new List<string>(other._tracks);
    }

    public void Add(string track)
    {
        _tracks.Add(track);
    }

    public void Rename(string title)
    {
        ArgumentException.ThrowIfNullOrEmpty(title);
        _title = title;
    }

    public string Describe()
    {
        return $"{_title} ({_tracks.Count}): {string.Join(", ", _tracks)}";
    }
}
