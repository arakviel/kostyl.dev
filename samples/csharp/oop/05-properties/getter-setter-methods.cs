// Доступ до private-поля через пару методів, як це роблять у C++
Student student = new Student();
student.SetGrade(10);
student.SetGrade(student.GetGrade() + 1);
Console.WriteLine($"оцінка: {student.GetGrade()}");

class Student
{
    private int _grade;

    public int GetGrade() => _grade;

    public void SetGrade(int value)
    {
        _grade = value;
    }
}
