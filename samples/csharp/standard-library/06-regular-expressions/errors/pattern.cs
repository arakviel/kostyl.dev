// Шаблон у GeneratedRegex компілятор перевіряє заздалегідь
using System.Text.RegularExpressions;

Console.WriteLine(Patterns.Broken().IsMatch("a"));

partial class Patterns
{
    [GeneratedRegex("(a")]
    public static partial Regex Broken();
}
