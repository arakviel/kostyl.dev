// Метод Deconstruct дозволяє розкласти об'єкт на змінні
Student student = new Student("Олена", 11);

var (name, grade) = student;
Console.WriteLine($"{name}: {grade}");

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
