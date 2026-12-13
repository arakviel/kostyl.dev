// Заморожені колекції: один раз побудувати, багато разів читати
using System.Collections.Frozen;

Dictionary<string, int> codes = new() { ["UA"] = 380, ["PL"] = 48, ["DE"] = 49 };

FrozenDictionary<string, int> frozen = codes.ToFrozenDictionary();
codes["FR"] = 33;

Console.WriteLine($"Count: {frozen.Count}, UA: {frozen["UA"]}, є FR: {frozen.ContainsKey("FR")}");

FrozenSet<string> keywords = new[] { "if", "for", "while", "if" }.ToFrozenSet();
Console.WriteLine($"{keywords.Count} {keywords.Contains("for")} {keywords.Contains("goto")}");

try
{
    ((IDictionary<string, int>)frozen).Add("IT", 39);
}
catch (NotSupportedException ex)
{
    Console.WriteLine(ex.GetType().Name);
}
