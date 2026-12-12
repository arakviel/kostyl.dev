// Два класи з однаковими членами: той самий код написано двічі
Student student = new Student("Олена", 2);
Teacher teacher = new Teacher("Андрій", "Алгоритми");

student.Introduce();
teacher.Introduce();

class Student
{
    public string Name { get; }
    public int Course { get; }

    public Student(string name, int course) => (Name, Course) = (name, course);

    public void Introduce() => Console.WriteLine($"Я {Name}.");
}

class Teacher
{
    public string Name { get; }
    public string Subject { get; }

    public Teacher(string name, string subject) => (Name, Subject) = (name, subject);

    public void Introduce() => Console.WriteLine($"Я {Name}.");
}
