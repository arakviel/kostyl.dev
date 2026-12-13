// Групи: частини збігу за номером або іменем
using System.Text.RegularExpressions;

string text = "Заняття 13.12.2026 та 05.01.2027";
string pattern = @"(?<day>\d{2})\.(?<month>\d{2})\.(?<year>\d{4})";

foreach (Match match in Regex.Matches(text, pattern))
{
    DateOnly date = new(
        int.Parse(match.Groups["year"].Value),
        int.Parse(match.Groups["month"].Value),
        int.Parse(match.Groups["day"].ValueSpan));

    Console.WriteLine($"{match.Value} -> {date:yyyy-MM-dd}, {date.DayOfWeek}");
}

Match numbered = Regex.Match("ширина=1920", @"(\w+)=(\d+)");
Console.WriteLine($"{numbered.Groups[0].Value} | {numbered.Groups[1].Value} | {numbered.Groups[2].Value}");

Match laugh = Regex.Match("ха-ха-ха!", "(?:ха-)+ха");
Console.WriteLine($"{laugh.Value}, груп: {laugh.Groups.Count}");
