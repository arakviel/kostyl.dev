// Рівність за значенням: ==, Equals, GetHashCode і колекції
Track first = new Track("Дощ", "Полин", 215);
Track second = new Track("Дощ", "Полин", 215);
Track longer = new Track("Дощ", "Полин", 216);

Console.WriteLine($"first == second: {first == second}");
Console.WriteLine($"first != longer: {first != longer}");
Console.WriteLine($"ReferenceEquals: {ReferenceEquals(first, second)}");
Console.WriteLine($"однакові хеші: {first.GetHashCode() == second.GetHashCode()}");

HashSet<Track> library = [first, second, longer];
Console.WriteLine($"у множині: {library.Count}");

Dictionary<Track, int> plays = new Dictionary<Track, int>();
plays[first] = 1;
plays[second] = plays[second] + 1;
Console.WriteLine($"прослуховувань: {plays[first]}");

object song = new Song("Дощ", "Полин", 215);
Console.WriteLine($"Track і Song: {first.Equals(song)}");

record Track(string Title, string Artist, int Seconds);

record Song(string Title, string Artist, int Seconds);
