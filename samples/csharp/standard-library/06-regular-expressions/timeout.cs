// Шаблон, який на невдалому тексті перебирає мільйони варіантів
using System.Text.RegularExpressions;

string input = new string('a', 40) + "!";

var risky = new Regex("^(a+)+$", RegexOptions.None, TimeSpan.FromMilliseconds(200));

try
{
    Console.WriteLine(risky.IsMatch(input));
}
catch (RegexMatchTimeoutException ex)
{
    Console.WriteLine($"перервано через {ex.MatchTimeout.TotalMilliseconds} мс");
}

Console.WriteLine(new Regex("^(a+)+$", RegexOptions.NonBacktracking).IsMatch(input));
Console.WriteLine(new Regex("^a+$").IsMatch(input));
