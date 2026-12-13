// Якорі: де в тексті має бути збіг
using System.Text.RegularExpressions;

Console.WriteLine(Regex.IsMatch("abc123", @"\d+"));
Console.WriteLine(Regex.IsMatch("abc123", @"^\d+$"));
Console.WriteLine(Regex.IsMatch("123", @"^\d+$"));

string input = "123\n";
Console.WriteLine($"$  пропускає кінцевий перенос: {Regex.IsMatch(input, @"^\d+$")}");
Console.WriteLine($@"\z — лише справжній кінець:    {Regex.IsMatch(input, @"^\d+\z")}");

string text = "кіт, котик, скіт і кіт";
Console.WriteLine(Regex.Matches(text, "кіт").Count);
Console.WriteLine(Regex.Matches(text, @"\bкіт\b").Count);
