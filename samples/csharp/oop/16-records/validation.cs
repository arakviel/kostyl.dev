// Перевірка лише в початковому значенні не бачить with
Weak weak = new Weak(10) with { Seconds = -5 };
Console.WriteLine(weak);

Track track = new Track("Дощ", 215);

try
{
    Track broken = track with { Seconds = -5 };
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("with: відхилено");
}

try
{
    Track empty = new Track("Ніч", 0);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("конструктор: відхилено");
}

record Weak(int Seconds)
{
    public int Seconds { get; init; } =
        Seconds > 0 ? Seconds : throw new ArgumentOutOfRangeException(nameof(Seconds));
}

record Track(string Title, int Seconds)
{
    public int Seconds { get; init => field = Positive(value); } = Positive(Seconds);

    private static int Positive(int value) =>
        value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
}
