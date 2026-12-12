// Своя властивість не використовує параметр: значення губиться
Console.WriteLine(new Track("Дощ", 215));

record Track(string Title, int Seconds)
{
    public int Seconds { get; init; }
}
