// Порівняння GetType() вимагає однакового фактичного типу в обох об'єктів
Tag plain = new Tag("csharp");
Tag colored = new ColorTag("csharp", "синій");

Console.WriteLine($"plain.Equals(colored): {plain.Equals(colored)}");
Console.WriteLine($"colored.Equals(plain): {colored.Equals(plain)}");
Console.WriteLine($"colored.Equals(такий самий): {colored.Equals(new ColorTag("csharp", "синій"))}");

class Tag
{
    public string Name { get; }

    public Tag(string name) => Name = name;

    public override bool Equals(object? obj) =>
        obj is Tag other && other.GetType() == GetType() && Name == other.Name;

    public override int GetHashCode() => Name.GetHashCode();
}

class ColorTag : Tag
{
    public string Color { get; }

    public ColorTag(string name, string color) : base(name) => Color = color;

    public override bool Equals(object? obj) =>
        base.Equals(obj) && obj is ColorTag other && Color == other.Color;

    public override int GetHashCode() => HashCode.Combine(Name, Color);
}
