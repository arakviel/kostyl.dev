// Усі способи оголосити запис
Track track = new Track("Дощ", "Полин", 215);
Genre genre = new Genre("рок");
Album album = new Album { Title = "Весна", Year = 2024 };
Rating rating = new Rating(4);
Point point = new Point(1, 2);
Size size = new Size(3, 4);

Console.WriteLine(track);
Console.WriteLine(genre);
Console.WriteLine(album);
Console.WriteLine(rating);
Console.WriteLine(point);
Console.WriteLine(size);

record Track(string Title, string Artist, int Seconds);

record class Genre(string Name);

record Album
{
    public required string Title { get; init; }

    public int Year { get; init; }
}

record Rating(int Stars)
{
    public string Bar => new string('*', Stars);
}

record struct Point(int X, int Y);

readonly record struct Size(int Width, int Height);
