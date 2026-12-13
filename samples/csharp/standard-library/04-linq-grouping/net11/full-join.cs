// .NET 11: повне з'єднання та результат-кортеж без лямбди результату
List<Student> students =
[
    new("Олена", "КН-21"),
    new("Юрій", "КН-24")
];

List<Group> groups =
[
    new("КН-21", "Петренко"),
    new("КН-23", "Мельник")
];

foreach (var (student, group) in students.FullJoin(groups, s => s.Group, g => g.Code))
{
    Console.WriteLine($"{student?.Name ?? "нікого"} | {group?.Code ?? "немає групи"}");
}

foreach (var (student, group) in students.Join(groups, s => s.Group, g => g.Code))
{
    Console.WriteLine($"{student.Name} — {group.Curator}");
}

record Student(string Name, string Group);

record Group(string Code, string Curator);
