// Перевірка оточення, яке не входить у збіг
using System.Text.RegularExpressions;

string prices = "хліб 25 грн, сир $7, вода 12 грн";

var hryvnias = Regex.Matches(prices, @"\d+(?= грн)").Select(m => m.Value);
var dollars = Regex.Matches(prices, @"(?<=\$)\d+").Select(m => m.Value);

Console.WriteLine($"грн: {string.Join(", ", hryvnias)}");
Console.WriteLine($"$:   {string.Join(", ", dollars)}");

string password = @"^(?=.*\p{Lu})(?=.*\d)(?!.*\s).{8,}$";

foreach (string candidate in new[] { "пароль", "Пароль2026", "Пароль 2026", "пароль2026" })
{
    Console.WriteLine($"{candidate,-12} {Regex.IsMatch(candidate, password)}");
}
