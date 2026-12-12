// Два треки з однаковими даними — для класу це два різні об'єкти
Track first = new Track("Дощ", "Полин", 215);
Track second = new Track("Дощ", "Полин", 215);

Console.WriteLine(first == second);
Console.WriteLine(first.Equals(second));
Console.WriteLine(first);

class Track
{
    public Track(string title, string artist, int seconds)
    {
        Title = title;
        Artist = artist;
        Seconds = seconds;
    }

    public string Title { get; }

    public string Artist { get; }

    public int Seconds { get; }
}
