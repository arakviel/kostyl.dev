// Таблиця лідерів: природний порядок за рейтингом, окремий порядок за перемогами
List<Player> players =
[
    new("Оля", 1500, 8),
    new("Богдан", 1800, 5),
    new("Ігор", 1500, 12),
    new("Анна", 900, 7),
];

players.Sort();
Print("за рейтингом");

players.Sort(new ByWins());
Print("за перемогами");

void Print(string title)
{
    Console.WriteLine($"{title}:");

    foreach (Player player in players)
    {
        Console.WriteLine($"  {player}");
    }
}

class Player : IComparable<Player>
{
    public string Name { get; }

    public int Rating { get; }

    public int Wins { get; }

    public Player(string name, int rating, int wins)
    {
        Name = name;
        Rating = rating;
        Wins = wins;
    }

    public int CompareTo(Player? other)
    {
        if (other is null)
        {
            return 1;
        }

        int byRating = other.Rating.CompareTo(Rating);
        return byRating != 0 ? byRating : string.CompareOrdinal(Name, other.Name);
    }

    public override string ToString() => $"{Name}: {Rating}, перемог {Wins}";
}

class ByWins : IComparer<Player>
{
    public int Compare(Player? left, Player? right) => (right?.Wins ?? 0).CompareTo(left?.Wins ?? 0);
}
