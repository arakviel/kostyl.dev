// Шаблон властивостей: перевірка вмісту об'єкта
Student[] students =
[
    new("Олена", 96, true),
    new("Петро", 74, true),
    new("Ірина", 91, false),
    new("", 0, false)
];

foreach (Student student in students)
{
    string decision = student switch
    {
        { Name.Length: 0 } => "запис без імені",
        { Grade: >= 90, Budget: true } => "підвищена стипендія",
        { Grade: >= 90 } => "відзнака",
        { Grade: >= 60 } passed => $"{passed.Name}: складено",
        _ => "перескладання"
    };

    Console.WriteLine(decision);
}

string word = "код";

Console.WriteLine(word is { Length: 3 });
Console.WriteLine(word is { Length: > 5 });

record Student(string Name, int Grade, bool Budget);
