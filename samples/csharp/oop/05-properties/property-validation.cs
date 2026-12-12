// set перевіряє значення, а конструктор записує через властивість
Student student = new Student("Олена", 10);
Console.WriteLine($"{student.Name}: {student.Grade}");

try
{
    student.Grade = 15;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.ParamName} = {ex.ActualValue} відхилено");
}

Console.WriteLine($"{student.Name}: {student.Grade}");

try
{
    Student other = new Student("Тарас", 0);
    Console.WriteLine(other.Name);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"об'єкт не створено: {ex.ActualValue}");
}

class Student
{
    private int _grade;
    private string _name;

    public Student(string name, int grade)
    {
        _name = name;
        Grade = grade;
    }

    public string Name
    {
        get { return _name; }
    }

    public int Grade
    {
        get { return _grade; }
        set
        {
            if (value < 1 || value > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "оцінка має бути від 1 до 12");
            }
            _grade = value;
        }
    }
}
