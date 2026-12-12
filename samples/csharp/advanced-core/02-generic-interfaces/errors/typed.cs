// IComparable<Grade> приймає лише Grade, і помилку видно під час build
Grade excellent = new Grade(95);
Console.WriteLine(excellent.CompareTo(80));

readonly struct Grade : IComparable<Grade>
{
    public Grade(int points) => Points = points;

    public int Points { get; }

    public int CompareTo(Grade other) => Points.CompareTo(other.Points);
}
