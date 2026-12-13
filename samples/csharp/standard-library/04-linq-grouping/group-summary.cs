// Підсумок за кожною групою: кількість, середнє, найкращий
List<Student> students =
[
    new("Олена", "КН-21", 91),
    new("Богдан", "КН-22", 68),
    new("Ірина", "КН-21", 84),
    new("Марко", "КН-22", 77),
    new("Софія", "КН-21", 59)
];

var report = students
    .GroupBy(s => s.Group)
    .Select(g => new
    {
        Group = g.Key,
        Count = g.Count(),
        Average = g.Average(s => s.Score),
        Best = g.MaxBy(s => s.Score)!.Name
    })
    .OrderByDescending(row => row.Average);

foreach (var row in report)
{
    Console.WriteLine($"{row.Group}: {row.Count}, середній {row.Average:F1}, кращий {row.Best}");
}

var query =
    from s in students
    group s by s.Group into g
    where g.Count() > 2
    orderby g.Key
    select $"{g.Key} ({g.Count()})";

Console.WriteLine(string.Join(", ", query));

record Student(string Name, string Group, int Score);
