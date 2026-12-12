// Члени запису порівнюються власним Equals свого типу
Release first = new Release("Дощ", new Artist("Полин"));
Release second = new Release("Дощ", new Artist("Полин"));
Console.WriteLine($"вкладений запис: {first == second}");

Playlist morning = new Playlist("Ранок", ["Дощ"]);
Playlist other = new Playlist("Ранок", ["Дощ"]);
Console.WriteLine($"однакові списки:  {morning == other}");
Console.WriteLine(morning);

record Artist(string Name);

record Release(string Title, Artist Artist);

record Playlist(string Name, List<string> Tracks);
