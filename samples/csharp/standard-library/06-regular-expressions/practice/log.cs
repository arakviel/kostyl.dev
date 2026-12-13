// Рівень 2. Розбір журналу в записи
using System.Text.RegularExpressions;

string log = """
    2026-12-13 09:15:02 INFO  [auth] вхід користувача olena
    2026-12-13 09:16:40 ERROR [db] тайм-аут з'єднання
    сміття в журналі
    2026-12-13 09:17:05 WARN  [auth] невдала спроба входу
    2026-12-13 09:20:11 ERROR [auth] обліковий запис заблоковано
    """;

var line = new Regex(
    @"^(?<date>\S+) (?<time>\S+) (?<level>INFO|WARN|ERROR)\s+\[(?<source>\w+)\] (?<message>.+?)\r?$",
    RegexOptions.Multiline);

List<Entry> entries = line.Matches(log)
    .Select(m => new Entry(m.Groups["time"].Value, m.Groups["level"].Value, m.Groups["source"].Value, m.Groups["message"].Value))
    .ToList();

Console.WriteLine($"розпізнано: {entries.Count}");

foreach (var bySource in entries.GroupBy(e => e.Source))
{
    Console.WriteLine($"{bySource.Key}: {string.Join(", ", bySource.CountBy(e => e.Level).Select(p => $"{p.Key}={p.Value}"))}");
}

foreach (Entry entry in entries.Where(e => e.Level == "ERROR"))
{
    Console.WriteLine($"{entry.Time} {entry.Message}");
}

record Entry(string Time, string Level, string Source, string Message);
