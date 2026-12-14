// Рівень 1. Готовий генератор регулярних виразів
using System.Text.RegularExpressions;

foreach (string code in new[] { "КН-21", "КН-7", "kn-21", "ІПЗ-101" })
{
    Console.WriteLine($"{code}: {(Codes.Group().IsMatch(code) ? "добре" : "не схоже на групу")}");
}

static partial class Codes
{
    [GeneratedRegex("^[А-ЯІЇЄ]{2,3}-[0-9]{2,3}$")]
    public static partial Regex Group();
}
