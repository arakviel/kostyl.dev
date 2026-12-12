// Практичне завдання 1: картка студента
Student student = new Student("Олена Коваль");
student.MathGrade = 11;
student.CodeGrade = 12;
Console.WriteLine($"{student.Name}: середній бал {student.Average:F1}");

try
{
    student.MathGrade = 13;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відхилено: {ex.ActualValue}");
}

Console.WriteLine($"{student.Name}: середній бал {student.Average:F1}");

class Student
{
    public string Name { get; }

    public int MathGrade
    {
        get;
        set => field = Check(value);
    } = 1;

    public int CodeGrade
    {
        get;
        set => field = Check(value);
    } = 1;

    public double Average => (MathGrade + CodeGrade) / 2.0;

    public Student(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    private static int Check(int grade)
    {
        if (grade < 1 || grade > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(grade), grade, "оцінка має бути від 1 до 12");
        }
        return grade;
    }
}
