// Віртуальний метод вибирається за типом об'єкта, а не змінної
Person[] people = [new Person("Гість"), new Student("Олена"), new Teacher("Андрій")];

foreach (Person person in people)
{
    person.Introduce();
}

class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;

    public virtual void Introduce() => Console.WriteLine($"{Name}: людина");
}

class Student : Person
{
    public Student(string name) : base(name) { }

    public override void Introduce() => Console.WriteLine($"{Name}: студент");
}

class Teacher : Person
{
    public Teacher(string name) : base(name) { }

    public override void Introduce() => Console.WriteLine($"{Name}: викладач");
}
