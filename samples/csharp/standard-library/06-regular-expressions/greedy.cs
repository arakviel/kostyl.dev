// Жадібні квантифікатори беруть якнайбільше, ліниві — якнайменше
using System.Text.RegularExpressions;

string html = "<b>жирний</b> і <i>курсив</i>";

Print("<.*>");
Print("<.*?>");
Print("<[^>]*>");

void Print(string pattern)
{
    var values = Regex.Matches(html, pattern).Select(m => m.Value);
    Console.WriteLine($"{pattern,-8} {string.Join("  ", values)}");
}
