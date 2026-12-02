// Розв'язок «Спробуйте: сховати поле»
Student student = new Student();
student.name = "Олена";
student.SetGrade(90);
Console.WriteLine($"{student.name}: {student.GetGrade()}");

try
{
    student.SetGrade(120);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"відмова: {ex.ParamName} = {ex.ActualValue}");
}
Console.WriteLine($"оцінка після відмови: {student.GetGrade()}");

class Student
{
    public string name = "";
    private int _grade;

    public void SetGrade(int value)
    {
        if (value < 0 || value > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "оцінка має бути від 0 до 100");
        }
        _grade = value;
    }

    public int GetGrade() => _grade;
}
