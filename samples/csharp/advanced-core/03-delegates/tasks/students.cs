// Відбір, порядок і перетворення без власних циклів
List<Student> students =
[
    new Student("Павло", 58),
    new Student("Олена", 91),
    new Student("Андрій", 74),
    new Student("Ірина", 45)
];

List<Student> passed = students.FindAll(Rules.Passed);
passed.Sort(Rules.BestFirst);

Console.WriteLine(string.Join(", ", passed.ConvertAll(Rules.NameOf)));
Console.WriteLine(students.RemoveAll(Rules.Passed));
Console.WriteLine(string.Join(", ", students.ConvertAll(Rules.NameOf)));

record Student(string Name, int Score);

static class Rules
{
    public static bool Passed(Student student) => student.Score >= 60;

    public static int BestFirst(Student left, Student right) => right.Score.CompareTo(left.Score);

    public static string NameOf(Student student) => student.Name;
}
