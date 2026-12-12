// Запис наслідує запис; with і порівняння враховують справжній тип
Track studio = new Track("Дощ", "Полин", 215);
Track live = new LiveTrack("Дощ", "Полин", 215, "Львів");

Console.WriteLine(live);
Console.WriteLine($"studio == live: {studio == live}");

Track renamed = live with { Title = "Дощ (концерт)" };
Console.WriteLine(renamed);

record Track(string Title, string Artist, int Seconds);

record LiveTrack(string Title, string Artist, int Seconds, string City) : Track(Title, Artist, Seconds);
