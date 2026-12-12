// Перетворення до базового типу неявне й не змінює об'єкт
Student student = new Student("Олена");
Person person = student;

Console.WriteLine($"той самий об'єкт: {ReferenceEquals(person, student)}");
Console.WriteLine($"тип об'єкта: {person.GetType().Name}");

Person[] people = [student, new Teacher("Андрій"), new Person("Гість")];
foreach (Person item in people)
{
    Print(item);
}

void Print(Person someone) => Console.WriteLine($"{someone.GetType().Name,-8} {someone.Name}");

class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;
}

class Student : Person
{
    public Student(string name) : base(name) { }
}

class Teacher : Person
{
    public Teacher(string name) : base(name) { }
}
