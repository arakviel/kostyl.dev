// Приховані методи вибираються за типом змінної: цикл по Person[] не бачить похідних версій
Person[] people = [new Student("Олена"), new Teacher("Андрій")];

foreach (Person person in people)
{
    person.Introduce();
}

class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;

    public void Introduce() => Console.WriteLine($"{Name}: людина");
}

class Student : Person
{
    public Student(string name) : base(name) { }

    public new void Introduce() => Console.WriteLine($"{Name}: студент");
}

class Teacher : Person
{
    public Teacher(string name) : base(name) { }

    public new void Introduce() => Console.WriteLine($"{Name}: викладач");
}
