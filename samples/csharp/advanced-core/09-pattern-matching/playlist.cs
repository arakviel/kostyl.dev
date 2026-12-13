// Шаблони вкладаються один в одного
Playlist[] playlists =
[
    new("ранок", [new("Зоря", 95), new("Кава", 210)]),
    new("вечір", [new("Сюїта", 900)]),
    new("чернетка", [])
];

foreach (Playlist playlist in playlists)
{
    string text = playlist switch
    {
        { Tracks: [] } => $"{playlist.Name}: немає треків",
        { Tracks: [{ Seconds: > 600 } only] } => $"один довгий трек: {only.Title}",
        { Tracks: [{ Seconds: < 120 } first, ..] } => $"починається з короткого: {first.Title}",
        { Name: var name, Tracks.Count: var count } => $"{name}: треків {count}"
    };

    Console.WriteLine(text);
}

record Track(string Title, int Seconds);

record Playlist(string Name, List<Track> Tracks);
