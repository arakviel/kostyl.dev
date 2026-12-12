// Відстані, які читаються як текст: 2.Km + 350.Meters
Distance toSchool = 2.Km + 350.Meters;
Distance toShop = 900.Meters;

Console.WriteLine(toSchool);
Console.WriteLine(toSchool + toShop);
Console.WriteLine(toSchool > toShop);

record struct Distance(int Value)
{
    public override string ToString() => $"{Value} м";
}

static class DistanceExtensions
{
    extension(int number)
    {
        public Distance Km => new Distance(number * 1000);

        public Distance Meters => new Distance(number);
    }

    extension(Distance)
    {
        public static Distance operator +(Distance left, Distance right) => new Distance(left.Value + right.Value);

        public static bool operator >(Distance left, Distance right) => left.Value > right.Value;

        public static bool operator <(Distance left, Distance right) => left.Value < right.Value;
    }
}
