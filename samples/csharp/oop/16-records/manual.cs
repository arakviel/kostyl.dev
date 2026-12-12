// Щоб клас порівнювався за значенням, усе це пишуть руками
Track first = new Track("Дощ", "Полин", 215);
Track second = new Track("Дощ", "Полин", 215);

Console.WriteLine(first == second);
Console.WriteLine(first.Equals(second));
Console.WriteLine(first);

sealed class Track : IEquatable<Track>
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

    public bool Equals(Track? other) =>
        other is not null && Title == other.Title && Artist == other.Artist && Seconds == other.Seconds;

    public override bool Equals(object? obj) => Equals(obj as Track);

    public override int GetHashCode() => HashCode.Combine(Title, Artist, Seconds);

    public static bool operator ==(Track? left, Track? right) => left is null ? right is null : left.Equals(right);

    public static bool operator !=(Track? left, Track? right) => !(left == right);

    public override string ToString() => $"Track {{ Title = {Title}, Artist = {Artist}, Seconds = {Seconds} }}";
}
