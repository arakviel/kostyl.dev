// Те саме запитом LINQ: що вибрати, а не як обходити
List<Student> students =
[
    new("Богдан", "КН-22", 68),
    new("Ірина", "КН-21", 84),
    new("Марко", "КН-22", 77),
    new("Софія", "КН-21", 59),
    new("Олена", "КН-21", 91)
];

IEnumerable<string> names = students
    .Where(student => student.Score >= 75)
    .OrderByDescending(student => student.Score)
    .Select(student => student.Name);

foreach (string name in names)
{
    Console.WriteLine(name);
}

record Student(string Name, string Group, int Score);
