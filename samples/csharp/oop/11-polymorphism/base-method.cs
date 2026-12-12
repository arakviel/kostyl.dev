// base.Describe() викликає реалізацію базового класу, а похідний дописує своє
Person[] people = [new Person("Гість"), new Student("Олена", 2), new Monitor("Ігор", 3, "ІПЗ-31")];

foreach (Person person in people)
{
    Console.WriteLine(person.Describe());
}

class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;

    public virtual string Describe() => $"ім'я: {Name}";
}

class Student : Person
{
    public int Course { get; }

    public Student(string name, int course) : base(name) => Course = course;

    public override string Describe() => $"{base.Describe()}, курс: {Course}";
}

class Monitor : Student
{
    public string Group { get; }

    public Monitor(string name, int course, string group) : base(name, course) => Group = group;

    public override string Describe() => $"{base.Describe()}, староста {Group}";
}
