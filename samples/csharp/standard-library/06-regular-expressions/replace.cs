// Заміна: рядком із посиланнями на групи або функцією
using System.Text.RegularExpressions;

string text = "народження 24.08.1991, екзамен 15.01.2027";
string pattern = @"(?<day>\d{2})\.(?<month>\d{2})\.(?<year>\d{4})";

Console.WriteLine(Regex.Replace(text, pattern, "${year}-${month}-${day}"));
Console.WriteLine(Regex.Replace("Шевченко Тарас", @"(\w+) (\w+)", "$2 $1"));
Console.WriteLine(Regex.Replace("  зайві    пробіли   тут ", @"\s+", " ").Trim());

string raised = Regex.Replace("сир 189 грн, чай 65 грн", @"\d+(?= грн)",
    match => (int.Parse(match.Value) * 110 / 100).ToString());
Console.WriteLine(raised);
