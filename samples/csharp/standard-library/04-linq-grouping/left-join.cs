// LeftJoin та RightJoin (.NET 10): пара є навіть без відповідника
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

var left = students.LeftJoin(
    groups,
    s => s.Group,
    g => g.Code,
    (s, g) => $"{s.Name} — {g?.Curator ?? "без куратора"}");

Console.WriteLine($"left:  {string.Join("; ", left)}");

var right = students.RightJoin(
    groups,
    s => s.Group,
    g => g.Code,
    (s, g) => $"{g.Code} — {s?.Name ?? "нікого"}");

Console.WriteLine($"right: {string.Join("; ", right)}");

// так лівое з'єднання записували до .NET 10
var old =
    from s in students
    join g in groups on s.Group equals g.Code into matches
    from g in matches.DefaultIfEmpty()
    select $"{s.Name} — {g?.Curator ?? "без куратора"}";

Console.WriteLine($"old:   {string.Join("; ", old)}");

record Student(string Name, string Group);

record Group(string Code, string Curator);
