// Скільки разів повторюється попередній елемент
using System.Text.RegularExpressions;

string[] samples = ["ac", "abc", "abbc", "abbbbc"];

foreach (string pattern in new[] { "ab*c", "ab+c", "ab?c", "ab{2}c", "ab{2,}c", "ab{1,2}c" })
{
    var matched = samples.Where(s => Regex.IsMatch(s, $"^{pattern}$"));
    Console.WriteLine($"{pattern,-9} {string.Join(" ", matched)}");
}
