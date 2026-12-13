// GroupBy розкладає елементи по групах за ключем
List<Student> students =
[
    new("Олена", "КН-21", 91),
    new("Богдан", "КН-22", 68),
    new("Ірина", "КН-21", 84),
    new("Марко", "КН-22", 77),
    new("Софія", "КН-21", 59)
];

IEnumerable<IGrouping<string, Student>> groups = students.GroupBy(s => s.Group);

foreach (IGrouping<string, Student> group in groups)
{
    Console.WriteLine($"{group.Key}:");

    foreach (Student student in group)
    {
        Console.WriteLine($"  {student.Name} {student.Score}");
    }
}

record Student(string Name, string Group, int Score);
