// is перевіряє не лише клас, а й те, чи вміє об'єкт потрібне
Person[] people = [new Person("Гість"), new Teacher("Андрій"), new SeniorStudent("Марта")];

foreach (Person person in people)
{
    if (person is IMentor mentor)
    {
        Console.WriteLine($"{person.Name}: {mentor.Advise()}");
    }
    else
    {
        Console.WriteLine($"{person.Name}: не наставник");
    }
}

interface IMentor
{
    string Advise();
}

class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;
}

class Teacher : Person, IMentor
{
    public Teacher(string name) : base(name) { }

    public string Advise() => "консультація в середу";
}

class SeniorStudent : Person, IMentor
{
    public SeniorStudent(string name) : base(name) { }

    public string Advise() => "допоможе з лабораторною";
}
