// with створює копію зі зміненими властивостями
Track original = new Track("Дощ", "Полин", 215);
Track remix = original with { Title = "Дощ (remix)", Seconds = 240 };
Track copy = original with { };

Console.WriteLine(original);
Console.WriteLine(remix);
Console.WriteLine($"copy == original: {copy == original}");
Console.WriteLine($"той самий об'єкт: {ReferenceEquals(copy, original)}");

record Track(string Title, string Artist, int Seconds);
