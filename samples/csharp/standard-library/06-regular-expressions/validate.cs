// Перевірка формату введення
using System.Text.RegularExpressions;

(string Title, string Pattern, string[] Inputs)[] rules =
[
    ("телефон", @"^\+380\d{9}\z", ["+380671234567", "380671234567", "+38067123456"]),
    ("номер авто", @"^[A-Z]{2}\d{4}[A-Z]{2}\z", ["AA1234BB", "A1234BB"]),
    ("email", @"^[^@\s]+@[^@\s]+\.[^@\s]+\z", ["student@college.ua", "student@college", "a b@c.ua"])
];

foreach (var rule in rules)
{
    foreach (string input in rule.Inputs)
    {
        string verdict = Regex.IsMatch(input, rule.Pattern) ? "так" : "ні";
        Console.WriteLine($"{rule.Title,-11} {input,-20} {verdict}");
    }
}
