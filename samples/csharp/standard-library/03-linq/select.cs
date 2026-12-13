// Select перетворює кожен елемент
List<Student> students =
[
    new("Олена", "КН-21", 91),
    new("Богдан", "КН-22", 68),
    new("Ірина", "КН-21", 84)
];

Console.WriteLine(string.Join(", ", students.Select(s => s.Score)));
Console.WriteLine(string.Join(", ", students.Select((s, index) => $"{index + 1}. {s.Name}")));

var cards = students.Select(s => new { s.Name, Passed = s.Score >= 75 });

foreach (var card in cards)
{
    Console.WriteLine(card);
}

IEnumerable<(string Name, char Grade)> grades =
    students.Select(s => (s.Name, s.Score >= 90 ? 'A' : s.Score >= 75 ? 'B' : 'C'));

foreach (var (name, grade) in grades)
{
    Console.WriteLine($"{name}: {grade}");
}

record Student(string Name, string Group, int Score);
