// Класи символів і пастка з українськими літерами
using System.Text.RegularExpressions;

string text = "Київ, ї-жак № 7";

Print(@"\d", "цифра");
Print(@"\w", "літера, цифра, _");
Print(@"[^\w\s]", "інше");
Print(@"[а-яА-Я]", "діапазон а-я");
Print(@"[а-яіїєґА-ЯІЇЄҐ]", "з і ї є ґ");
Print(@"\p{L}", "будь-яка літера");

Console.WriteLine(Regex.IsMatch("٤٢", @"^\d+$"));
Console.WriteLine(Regex.IsMatch("٤٢", @"^[0-9]+$"));

void Print(string pattern, string title)
{
    string found = string.Concat(Regex.Matches(text, pattern).Select(m => m.Value));
    Console.WriteLine($"{pattern,-20} {title,-17} {found}");
}
