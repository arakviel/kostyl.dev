// Складений ключ, вибір елемента та власний порівнювач
List<Student> students =
[
    new("Олена", "КН-21", 91),
    new("Богдан", "КН-22", 68),
    new("Ірина", "КН-21", 84),
    new("Марко", "КН-22", 77),
    new("Софія", "КН-21", 59)
];

// ключ з двох ознак: кортеж порівнюється за значеннями
var cells = students.GroupBy(s => (s.Group, Passed: s.Score >= 75));

foreach (var cell in cells)
{
    Console.WriteLine($"{cell.Key.Group}, від 75: {cell.Key.Passed} — {cell.Count()}");
}

// другий аргумент: що класти в групу
var names = students.GroupBy(s => s.Group, s => s.Name);

foreach (var group in names)
{
    Console.WriteLine($"{group.Key}: {string.Join(", ", group)}");
}

string[] tags = ["CSharp", "linq", "csharp", "LINQ", "dotnet"];
var same = tags.GroupBy(t => t, StringComparer.OrdinalIgnoreCase);
Console.WriteLine(string.Join(", ", same.Select(g => $"{g.Key} x{g.Count()}")));

record Student(string Name, string Group, int Score);
