// Позиційний запис має Deconstruct
Track track = new Track("Дощ", "Полин", 215);

(string title, string artist, int seconds) = track;
Console.WriteLine($"{title} | {artist} | {seconds}");

var (name, _, length) = track;
Console.WriteLine($"{name}: {length} с");

Track[] tracks = [track, new Track("Ніч", "Полин", 187)];

foreach (var (current, _, time) in tracks)
{
    Console.WriteLine($"{current} - {time} с");
}

record Track(string Title, string Artist, int Seconds);
