// GroupJoin: для кожного елемента першої послідовності всі відповідні з другої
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

var rosters = groups.GroupJoin(
    students,
    group => group.Code,
    student => student.Group,
    (group, members) => new { group.Code, Members = members.Select(s => s.Name).ToList() });

foreach (var roster in rosters)
{
    Console.WriteLine($"{roster.Code} ({roster.Members.Count}): {string.Join(", ", roster.Members)}");
}

var query =
    from g in groups
    join s in students on g.Code equals s.Group into members
    select $"{g.Code}={members.Count()}";

Console.WriteLine(string.Join(" ", query));

record Student(string Name, string Group);

record Group(string Code, string Curator);
