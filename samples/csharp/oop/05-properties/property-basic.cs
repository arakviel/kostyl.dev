// Властивість: зовні виглядає як поле, усередині — два блоки коду
Student student = new Student();
student.Grade = 10;
student.Grade = student.Grade + 1;
Console.WriteLine($"оцінка: {student.Grade}");

class Student
{
    private int _grade;

    public int Grade
    {
        get
        {
            return _grade;
        }
        set
        {
            _grade = value;
        }
    }
}
