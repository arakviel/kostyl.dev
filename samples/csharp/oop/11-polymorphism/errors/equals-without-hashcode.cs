// Equals без GetHashCode: компілятор попереджає
Console.WriteLine(new Isbn("978-1").Equals(new Isbn("978-1")));

class Isbn
{
    public string Code { get; }

    public Isbn(string code) => Code = code;

    public override bool Equals(object? obj) => obj is Isbn other && Code == other.Code;
}
