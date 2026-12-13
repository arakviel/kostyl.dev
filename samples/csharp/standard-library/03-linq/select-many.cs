// SelectMany: з кожного елемента послідовність, і всі вони зливаються в одну
List<Group> groups =
[
    new("КН-21", ["Олена", "Ірина"]),
    new("КН-22", ["Богдан", "Марко", "Софія"]),
    new("КН-23", [])
];

IEnumerable<List<string>> nested = groups.Select(g => g.Students);
Console.WriteLine($"Select:     списків {nested.Count()}");

IEnumerable<string> flat = groups.SelectMany(g => g.Students);
Console.WriteLine($"SelectMany: імен {flat.Count()}: {string.Join(", ", flat)}");

IEnumerable<string> pairs = groups.SelectMany(
    g => g.Students,
    (g, student) => $"{student} ({g.Name})");
Console.WriteLine(string.Join(", ", pairs));

IEnumerable<string> query =
    from g in groups
    from student in g.Students
    select $"{student} ({g.Name})";
Console.WriteLine(string.Join(", ", query));

record Group(string Name, List<string> Students);
