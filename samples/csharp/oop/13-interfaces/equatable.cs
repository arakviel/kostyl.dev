// IEquatable<T> дає Equals із точним типом, і колекції викликають саме його
List<Isbn> codes = [new Isbn("978-1")];
Isbn wanted = new Isbn("978-1");

Console.WriteLine($"Contains: {codes.Contains(wanted)}");

object unknown = wanted;
Console.WriteLine($"Equals(object): {codes[0].Equals(unknown)}");

sealed class Isbn : IEquatable<Isbn>
{
    public string Code { get; }

    public Isbn(string code) => Code = code;

    public bool Equals(Isbn? other)
    {
        Console.WriteLine("  викликано Equals(Isbn)");
        return other is not null && Code == other.Code;
    }

    public override bool Equals(object? obj)
    {
        Console.WriteLine("  викликано Equals(object)");
        return Equals(obj as Isbn);
    }

    public override int GetHashCode() => Code.GetHashCode();
}
