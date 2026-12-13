// Шаблон, перетворений на C#-код під час компіляції
using System.Text.RegularExpressions;

Console.WriteLine(Patterns.Group().IsMatch("КН-21"));
Console.WriteLine(Patterns.Group().IsMatch("кн-21"));

var cached = new Regex(@"\d+");
Console.WriteLine(cached.Matches("a1 b22 c333").Count);
Console.WriteLine(ReferenceEquals(Patterns.Group(), Patterns.Group()));

partial class Patterns
{
    [GeneratedRegex(@"^\p{Lu}{2}-\d{2}\z")]
    public static partial Regex Group();
}
