// Неузагальнений IComparable приймає object, тому тип перевіряється лише під час виконання
Grade excellent = new Grade(95);
Grade good = new Grade(80);

Console.WriteLine(excellent.CompareTo(good));

try
{
    Console.WriteLine(excellent.CompareTo(80));
}
catch (ArgumentException error)
{
    Console.WriteLine(error.Message);
}

readonly struct Grade : IComparable
{
    public Grade(int points) => Points = points;

    public int Points { get; }

    public int CompareTo(object? obj)
    {
        if (obj is not Grade other)
        {
            throw new ArgumentException("Порівнювати можна лише з Grade");
        }

        return Points.CompareTo(other.Points);
    }
}
