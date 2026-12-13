// MinBy і MaxBy повертають елемент, а Min і Max — значення
List<Student> students =
[
    new("Олена", 91),
    new("Богдан", 68),
    new("Ірина", 84)
];

int top = students.Max(s => s.Score);
Student? best = students.MaxBy(s => s.Score);
Student? worst = students.MinBy(s => s.Score);

Console.WriteLine(top);
Console.WriteLine(best);
Console.WriteLine(worst);
Console.WriteLine(students.Sum(s => s.Score));
Console.WriteLine(students.Average(s => s.Score));

List<Student> nobody = [];
Console.WriteLine(nobody.MaxBy(s => s.Score) is null);

record Student(string Name, int Score);
