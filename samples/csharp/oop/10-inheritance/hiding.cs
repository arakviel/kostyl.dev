// Приховування: у похідному класі метод з тим самим підписом, позначений new
Student student = new Student("Олена", 2);
Person person = student;

Console.WriteLine("--- student.Introduce()");
student.Introduce();
Console.WriteLine("--- person.Introduce()");
person.Introduce();

class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;

    public void Introduce() => Console.WriteLine($"Я {Name}.");
}

class Student : Person
{
    public int Course { get; }

    public Student(string name, int course) : base(name) => Course = course;

    public new void Introduce()
    {
        base.Introduce();
        Console.WriteLine($"Навчаюся на {Course} курсі.");
    }
}
