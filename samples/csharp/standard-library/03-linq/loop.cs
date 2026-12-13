// Відмінники за спаданням бала: звичайний код без LINQ
List<Student> students =
[
    new("Богдан", "КН-22", 68),
    new("Ірина", "КН-21", 84),
    new("Марко", "КН-22", 77),
    new("Софія", "КН-21", 59),
    new("Олена", "КН-21", 91)
];

List<Student> passed = new();

foreach (Student student in students)
{
    if (student.Score >= 75)
    {
        passed.Add(student);
    }
}

passed.Sort((left, right) => right.Score.CompareTo(left.Score));

foreach (Student student in passed)
{
    Console.WriteLine(student.Name);
}

record Student(string Name, string Group, int Score);
