// Звичайний шаблон перевіряється лише під час виконання
using System.Text.RegularExpressions;

string pattern = "(a";

try
{
    Regex.IsMatch("a", pattern);
}
catch (RegexParseException ex)
{
    Console.WriteLine($"{ex.Error}, позиція {ex.Offset}");
}
