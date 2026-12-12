// Змінний запис у множині: після зміни його не знайти
Track track = new Track { Title = "Дощ" };
HashSet<Track> library = [track];

Console.WriteLine(library.Contains(track));

track.Title = "Ніч";

Console.WriteLine(library.Contains(track));
Console.WriteLine(library.Count);

record Track
{
    public string Title { get; set; } = "";
}
