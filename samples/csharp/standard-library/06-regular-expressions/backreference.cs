// Зворотне посилання: той самий текст, що вже захопила група
using System.Text.RegularExpressions;

string text = "Це це тест тест на на повтори слів";

foreach (Match match in Regex.Matches(text, @"\b(?<word>\w+)\s+\k<word>\b", RegexOptions.IgnoreCase))
{
    Console.WriteLine($"повтор: {match.Groups["word"].Value}");
}

Console.WriteLine(Regex.Replace(text, @"\b(\w+)\s+\1\b", "$1", RegexOptions.IgnoreCase));
Console.WriteLine(Regex.IsMatch("\"цитата'", @"^([""']).*\1$"));
Console.WriteLine(Regex.IsMatch("'цитата'", @"^([""']).*\1$"));
