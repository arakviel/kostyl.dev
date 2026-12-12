// Властивість без set захищає посилання, але не вміст списку
OpenPlaylist open = new OpenPlaylist();
open.Songs.Add("Щедрик");
open.Songs.Add("Червона рута");
open.Songs.Clear();
Console.WriteLine($"OpenPlaylist: пісень {open.Songs.Count}");

SafePlaylist safe = new SafePlaylist();
safe.Add("Щедрик");
safe.Add("Червона рута");
safe.Add("   ");
Console.WriteLine($"SafePlaylist: пісень {safe.Count}, перша: {safe.First}");

class OpenPlaylist
{
    public List<string> Songs { get; } = [];
}

class SafePlaylist
{
    private readonly List<string> _songs = [];

    public int Count => _songs.Count;

    public string First => _songs.Count > 0 ? _songs[0] : "немає";

    public void Add(string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            _songs.Add(title);
        }
    }
}
