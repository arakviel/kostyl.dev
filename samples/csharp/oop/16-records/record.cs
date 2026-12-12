// Те саме одним рядком: решту пише компілятор
Track first = new Track("Дощ", "Полин", 215);
Track second = new Track("Дощ", "Полин", 215);

Console.WriteLine(first == second);
Console.WriteLine(first.Equals(second));
Console.WriteLine(first);

record Track(string Title, string Artist, int Seconds);
