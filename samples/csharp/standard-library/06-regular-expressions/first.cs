// IsMatch, Match, Matches: чи є, перший збіг, усі збіги
using System.Text.RegularExpressions;

string text = "Замовлення 125 від 13.12.2026 на суму 450 грн";

Console.WriteLine(Regex.IsMatch(text, @"\d+"));

Match first = Regex.Match(text, @"\d+");
Console.WriteLine($"перший: {first.Value}, позиція {first.Index}, довжина {first.Length}");

foreach (Match match in Regex.Matches(text, @"\d+"))
{
    Console.Write($"[{match.Value}]");
}

Console.WriteLine();

Match date = Regex.Match(text, @"\d{2}\.\d{2}\.\d{4}");
Console.WriteLine($"дата: {date.Value}");

Match price = Regex.Match(text, @"\d+ дол");
Console.WriteLine($"долари: {price.Success}, значення [{price.Value}]");
