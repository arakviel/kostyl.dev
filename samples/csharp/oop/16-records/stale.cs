// Значення, обчислене під час створення, with не перераховує
Track track = new Track("Дощ", 215);
Track longer = track with { Seconds = 400 };

Console.WriteLine($"Length:   {longer.Length}");
Console.WriteLine($"Duration: {longer.Duration}");

record Track(string Title, int Seconds)
{
    public string Length => $"{Seconds / 60}:{Seconds % 60:00}";

    public string Duration { get; } = $"{Seconds / 60}:{Seconds % 60:00}";
}
