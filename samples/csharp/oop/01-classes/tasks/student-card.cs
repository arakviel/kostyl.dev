Student[] group = new Student[3];
string[] names = ["Олена", "Тарас", "Ірина"];
int[] grades = [90, 75, 84];

for (int i = 0; i < group.Length; i++)
{
    group[i] = new Student();
    group[i].name = names[i];
    group[i].grade = grades[i];
}

int sum = 0;
foreach (Student s in group)
{
    Console.WriteLine($"{s.name}: {s.grade}");
    sum += s.grade;
}
Console.WriteLine($"середня оцінка: {(double)sum / group.Length:F1}");

class Student
{
    public string name = "";
    public int grade;
}
