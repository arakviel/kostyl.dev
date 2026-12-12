// Власний конструктор копіювання: with отримує новий список
Playlist morning = new Playlist("Ранок", ["Дощ"]);
Playlist evening = morning with { Name = "Вечір" };
evening.Tracks.Add("Ніч");

Console.WriteLine($"треків у morning: {morning.Tracks.Count}");
Console.WriteLine($"треків у evening: {evening.Tracks.Count}");

record Playlist(string Name, List<string> Tracks)
{
    protected Playlist(Playlist original)
    {
        Name = original.Name;
        Tracks = new List<string>(original.Tracks);
    }
}
