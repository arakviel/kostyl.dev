// Рівень 1. Журнал: відбір, сортування, нумерація
List<Student> students =
[
    new("Олена", "КН-21", 91),
    new("Богдан", "КН-22", 68),
    new("Ірина", "КН-21", 84),
    new("Марко", "КН-22", 77),
    new("Софія", "КН-21", 59),
    new("Юрій", "КН-22", 95)
];

var lines = students
    .Where(s => s.Group == "КН-21")
    .OrderByDescending(s => s.Score)
    .Select((s, index) => $"{index + 1}. {s.Name} — {s.Score}");

foreach (string line in lines)
{
    Console.WriteLine(line);
}

Console.WriteLine($"усі склали: {students.All(s => s.Score >= 60)}");
Console.WriteLine($"є відмінники: {students.Any(s => s.Score >= 90)}");
Console.WriteLine($"середній бал: {students.Average(s => s.Score):F1}");

record Student(string Name, string Group, int Score);
