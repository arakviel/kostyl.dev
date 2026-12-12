// with копіює посилання на список, а не список
Playlist morning = new Playlist("Ранок", ["Дощ"]);
Playlist evening = morning with { Name = "Вечір" };
evening.Tracks.Add("Ніч");

Console.WriteLine($"треків у morning: {morning.Tracks.Count}");
Console.WriteLine($"той самий список: {ReferenceEquals(morning.Tracks, evening.Tracks)}");

record Playlist(string Name, List<string> Tracks);
