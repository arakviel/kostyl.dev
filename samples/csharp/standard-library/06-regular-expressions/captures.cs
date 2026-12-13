// Група під квантифікатором: Value — останнє значення, Captures — усі
using System.Text.RegularExpressions;

Match match = Regex.Match("10;20;30;", @"^(?:(?<number>\d+);)+\z");
Group number = match.Groups["number"];

Console.WriteLine(number.Value);
Console.WriteLine(string.Join(" ", number.Captures.Select(c => c.Value)));

Match optional = Regex.Match("15 грн", @"^(\d+)(\.\d{2})? грн\z");
Console.WriteLine($"копійки: {optional.Groups[2].Success}, [{optional.Groups[2].Value}]");
