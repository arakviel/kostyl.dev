// Через змінну типу інтерфейсу видно лише те, що оголошене в інтерфейсі
Student student = new Student("Олена", 2);
INamed named = student;

Console.WriteLine($"через INamed: {named.Name}");

if (named is Student same)
{
    Console.WriteLine($"після is: курс {same.Course}");
}

Show(student);
Show(new City("Луцьк"));

void Show(INamed item) => Console.WriteLine($"{item.GetType().Name}: {item.Name}");

interface INamed
{
    string Name { get; }
}

class Student : INamed
{
    public string Name { get; }

    public int Course { get; }

    public Student(string name, int course)
    {
        Name = name;
        Course = course;
    }
}

class City : INamed
{
    public string Name { get; }

    public City(string name) => Name = name;
}
