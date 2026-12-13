// Зворотна риска: звичайний, verbatim та raw-рядок
using System.Text.RegularExpressions;

string escaped = "\\d+\\.\\d+";
string verbatim = @"\d+\.\d+";
string raw = """\d+\.\d+""";

Console.WriteLine(escaped);
Console.WriteLine(escaped == verbatim && verbatim == raw);
Console.WriteLine(Regex.Match("версія 10.4", raw).Value);

string wanted = "1+1=2?";
Console.WriteLine(Regex.Escape(wanted));
Console.WriteLine(Regex.IsMatch("чи вірно 1+1=2?", Regex.Escape(wanted)));
Console.WriteLine(Regex.IsMatch("чи вірно 1+1=2?", wanted));
