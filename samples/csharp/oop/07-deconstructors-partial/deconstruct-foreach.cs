// Деконструкція в foreach: власні об'єкти та пари словника
List<Student> students = [new Student("Олена", 11), new Student("Тарас", 9)];

foreach (var (name, grade) in students)
{
    Console.WriteLine($"{name}: {grade}");
}

Dictionary<string, int> stock = new() { ["яблука"] = 10, ["груші"] = 4 };

foreach (var (product, count) in stock)
{
    Console.WriteLine($"{product} x {count}");
}

class Student
{
    public string Name { get; }
    public int Grade { get; }

    public Student(string name, int grade)
    {
        Name = name;
        Grade = grade;
    }

    public void Deconstruct(out string name, out int grade)
    {
        name = Name;
        grade = Grade;
    }
}
