// Конструктор похідного класу передає дані конструктору базового
Student student = new Student("Олена", 2);
student.Introduce();
Console.WriteLine($"курс: {student.Course}");

class Person
{
    public string Name { get; }

    public Person(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public void Introduce() => Console.WriteLine($"Я {Name}.");
}

class Student : Person
{
    public int Course { get; }

    public Student(string name, int course) : base(name)
    {
        Course = course;
    }
}
