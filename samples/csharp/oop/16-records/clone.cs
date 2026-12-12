// with — це виклик методу копіювання і запис у копію
Track original = new Track("Дощ", 215);
Track remix = original with { Seconds = 240 };

Console.WriteLine(remix);

record Track(string Title, int Seconds);
