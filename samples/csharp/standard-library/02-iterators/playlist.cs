// Власна колекція: IEnumerable<T> дає foreach, Add — ініціалізатор
using System.Collections;

Playlist playlist = new() { "Ранок", "Дорога", "Море" };

foreach (string track in playlist)
{
    Console.Write($"{track} ");
}

Console.WriteLine();

foreach (string track in playlist.Reversed)
{
    Console.Write($"{track} ");
}

Console.WriteLine();
Console.WriteLine(string.Join(", ", playlist));

Playlist short1 = ["Вечір", "Ніч"];
Console.WriteLine(string.Join(", ", short1));

class Playlist : IEnumerable<string>
{
    private readonly List<string> _tracks = new();

    public void Add(string track) => _tracks.Add(track);

    public IEnumerator<string> GetEnumerator()
    {
        foreach (string track in _tracks)
        {
            yield return track;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<string> Reversed
    {
        get
        {
            for (int i = _tracks.Count - 1; i >= 0; i--)
            {
                yield return _tracks[i];
            }
        }
    }
}
