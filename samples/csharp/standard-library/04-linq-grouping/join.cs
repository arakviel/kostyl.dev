// Join поєднує елементи двох послідовностей з однаковим ключем
List<Student> students =
[
    new("Олена", "КН-21"),
    new("Богдан", "КН-22"),
    new("Ірина", "КН-21"),
    new("Юрій", "КН-24")
];

List<Group> groups =
[
    new("КН-21", "Петренко"),
    new("КН-22", "Коваль"),
    new("КН-23", "Мельник")
];

IEnumerable<string> byMethod = students.Join(
    groups,
    student => student.Group,
    group => group.Code,
    (student, group) => $"{student.Name} — {group.Curator}");

Console.WriteLine(string.Join("; ", byMethod));

IEnumerable<string> byQuery =
    from student in students
    join g in groups on student.Group equals g.Code
    orderby g.Curator, student.Name
    select $"{g.Curator}: {student.Name}";

Console.WriteLine(string.Join("; ", byQuery));

record Student(string Name, string Group);

record Group(string Code, string Curator);
