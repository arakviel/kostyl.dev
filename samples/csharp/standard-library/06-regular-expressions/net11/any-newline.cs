// .NET 11: ^ та $ розуміють переноси \r\n
using System.Text.RegularExpressions;

string text = "a\r\nb\r\n";

Console.WriteLine(Regex.Matches(text, "^[ab]$", RegexOptions.Multiline).Count);
Console.WriteLine(Regex.Matches(text, "^[ab]\r?$", RegexOptions.Multiline).Count);
Console.WriteLine(Regex.Matches(text, "^[ab]$", RegexOptions.Multiline | RegexOptions.AnyNewLine).Count);
