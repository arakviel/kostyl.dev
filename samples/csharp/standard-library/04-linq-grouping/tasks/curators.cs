// Скільки студентів у кожного куратора, разом із нульовими
(string Name, string Group)[] students = [("Олена", "КН-21"), ("Богдан", "КН-22"), ("Ірина", "КН-21")];
(string Code, string Curator)[] groups = [("КН-21", "Петренко"), ("КН-22", "Коваль"), ("КН-23", "Мельник")];

var load = groups
    .GroupJoin(students, g => g.Code, s => s.Group, (g, members) => (g.Curator, Count: members.Count()))
    .OrderByDescending(row => row.Count);

foreach (var (curator, count) in load)
{
    Console.WriteLine($"{curator}: {count}");
}
