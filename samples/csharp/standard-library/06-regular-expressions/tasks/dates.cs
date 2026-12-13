// Усі дати з тексту у форматі ISO
using System.Text.RegularExpressions;

string text = "Здати 3.9.2026, переглянути 15.10.2026; не дата: 1.2.3";

foreach (Match match in Regex.Matches(text, @"\b(\d{1,2})\.(\d{1,2})\.(\d{4})\b"))
{
    int day = int.Parse(match.Groups[1].Value);
    int month = int.Parse(match.Groups[2].Value);
    int year = int.Parse(match.Groups[3].Value);

    Console.WriteLine($"{year:D4}-{month:D2}-{day:D2}");
}
