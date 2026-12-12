// Два індексатори в одному класі: за номером і за назвою
Playlist playlist = new Playlist();
playlist.Add("Щедрик", 184);
playlist.Add("Червона рута", 207);

Console.WriteLine($"пісня 1: {playlist[1]}");
Console.WriteLine($"Щедрик триває {playlist["Щедрик"]} с");
Console.WriteLine($"Плине кача: {playlist["Плине кача"]}");

class Playlist
{
    private readonly List<string> _titles = [];
    private readonly List<int> _seconds = [];

    public void Add(string title, int seconds)
    {
        _titles.Add(title);
        _seconds.Add(seconds);
    }

    public string this[int number] => _titles[number];

    public int this[string title]
    {
        get
        {
            int number = _titles.IndexOf(title);
            return number >= 0 ? _seconds[number] : -1;
        }
    }
}
