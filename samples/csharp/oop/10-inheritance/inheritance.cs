// Спільне оголошено в Person, а Student і Teacher його наслідують
Student student = new Student();
student.Name = "Олена";
student.Course = 2;

Teacher teacher = new Teacher();
teacher.Name = "Андрій";
teacher.Subject = "Алгоритми";

student.Introduce();
teacher.Introduce();
Console.WriteLine($"{student.Name}: {student.Course} курс");
Console.WriteLine($"{teacher.Name}: {teacher.Subject}");

class Person
{
    public string Name { get; set; } = "";

    public void Introduce() => Console.WriteLine($"Я {Name}.");
}

class Student : Person
{
    public int Course { get; set; }
}

class Teacher : Person
{
    public string Subject { get; set; } = "";
}
