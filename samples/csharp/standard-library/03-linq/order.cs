// Сортування за кількома ознаками
List<Student> students =
[
    new("Олена", "КН-21", 91),
    new("Богдан", "КН-22", 68),
    new("Ірина", "КН-21", 84),
    new("Марко", "КН-22", 91),
    new("Андрій", "КН-21", 68)
];

var rating = students
    .OrderByDescending(s => s.Score)
    .ThenBy(s => s.Name);

Console.WriteLine(string.Join(", ", rating.Select(s => $"{s.Name} {s.Score}")));

var byGroup = students
    .OrderBy(s => s.Group)
    .ThenByDescending(s => s.Score);

Console.WriteLine(string.Join(", ", byGroup.Select(s => $"{s.Group} {s.Name}")));

int[] numbers = [5, 1, 4, 2];
Console.WriteLine(string.Join(" ", numbers.Order()));
Console.WriteLine(string.Join(" ", numbers.OrderDescending()));
Console.WriteLine(string.Join(" ", numbers.Reverse()));
Console.WriteLine($"масив не змінився: {string.Join(" ", numbers)}");

string[] names = ["петро", "Анна", "анна", "Петро"];
Console.WriteLine(string.Join(" ", names.Order(StringComparer.OrdinalIgnoreCase)));

record Student(string Name, string Group, int Score);
