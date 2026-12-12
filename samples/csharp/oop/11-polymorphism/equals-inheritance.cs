// Перевірка через is приймає похідні класи, і рівність стає несиметричною
Tag plain = new Tag("csharp");
Tag colored = new ColorTag("csharp", "синій");

Console.WriteLine($"plain.Equals(colored): {plain.Equals(colored)}");
Console.WriteLine($"colored.Equals(plain): {colored.Equals(plain)}");

class Tag
{
    public string Name { get; }

    public Tag(string name) => Name = name;

    public override bool Equals(object? obj) => obj is Tag other && Name == other.Name;

    public override int GetHashCode() => Name.GetHashCode();
}

class ColorTag : Tag
{
    public string Color { get; }

    public ColorTag(string name, string color) : base(name) => Color = color;

    public override bool Equals(object? obj) =>
        obj is ColorTag other && base.Equals(other) && Color == other.Color;

    public override int GetHashCode() => HashCode.Combine(Name, Color);
}
