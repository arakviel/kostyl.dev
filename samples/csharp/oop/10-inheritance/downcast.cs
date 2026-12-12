// Перетворення до похідного типу: is, as або явне приведення
Person[] people = [new Student("Олена", 2), new Teacher("Андрій"), new Person("Гість")];

foreach (Person person in people)
{
    if (person is Student student)
    {
        Console.WriteLine($"{student.Name}: {student.Course} курс");
    }
    else
    {
        Console.WriteLine($"{person.Name}: не студент");
    }
}

Teacher? second = people[1] as Teacher;
Teacher? first = people[0] as Teacher;
Console.WriteLine($"people[1] as Teacher: {second?.Name ?? "null"}");
Console.WriteLine($"people[0] as Teacher: {first?.Name ?? "null"}");

try
{
    Student wrong = (Student)people[1];
    Console.WriteLine(wrong.Course);
}
catch (InvalidCastException ex)
{
    Console.WriteLine(ex.Message);
}

class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;
}

class Student : Person
{
    public int Course { get; }

    public Student(string name, int course) : base(name) => Course = course;
}

class Teacher : Person
{
    public Teacher(string name) : base(name) { }
}
