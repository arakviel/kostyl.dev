Seat[] sold = [new Seat(1, 5), new Seat(2, 5), new Seat(1, 5)];
HashSet<Seat> unique = new HashSet<Seat>(sold);

Console.WriteLine($"квитків: {sold.Length}, різних місць: {unique.Count}");
Console.WriteLine(string.Join("; ", unique));
Console.WriteLine($"місце 2/5 зайняте: {unique.Contains(new Seat(2, 5))}");

class Seat
{
    public int Row { get; }

    public int Number { get; }

    public Seat(int row, int number)
    {
        Row = row;
        Number = number;
    }

    public override bool Equals(object? obj) =>
        obj is Seat other && Row == other.Row && Number == other.Number;

    public override int GetHashCode() => HashCode.Combine(Row, Number);

    public override string ToString() => $"ряд {Row}, місце {Number}";
}
