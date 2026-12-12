// Значення з об'єкта переписують у змінні по одному
Student student = new Student("Олена", 11);

string name = student.Name;
int grade = student.Grade;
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
}
