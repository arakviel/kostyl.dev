// Рівень 3. Оцінки: студенти без жодної та середні за групами
(int Id, string Name, string Group)[] students =
[
    (1, "Олена", "КН-21"),
    (2, "Богдан", "КН-22"),
    (3, "Ірина", "КН-21"),
    (4, "Марко", "КН-22"),
    (5, "Софія", "КН-23")
];

(int StudentId, int Score)[] marks = [(1, 90), (1, 94), (2, 70), (3, 80), (3, 86), (2, 60)];

var rows = students
    .GroupJoin(marks, s => s.Id, m => m.StudentId, (s, own) => new
    {
        s.Name,
        s.Group,
        Average = own.Any() ? own.Average(m => m.Score) : (double?)null
    })
    .ToList();

foreach (var row in rows)
{
    Console.WriteLine($"{row.Name}: {(row.Average is double value ? value.ToString("F1") : "немає оцінок")}");
}

foreach (var group in rows.GroupBy(r => r.Group))
{
    double? average = group.Average(r => r.Average);

    Console.WriteLine($"{group.Key}: {(average is double value ? value.ToString("F1") : "немає даних")}");
}
