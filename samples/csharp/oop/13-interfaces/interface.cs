// Інтерфейс об'єднує класи з різних ієрархій за тим, що вони вміють
IPrintable[] queue = [new Invoice("А-17", 1200), new Student("Олена", "ІПЗ-21")];

foreach (IPrintable item in queue)
{
    item.Print();
}

interface IPrintable
{
    void Print();
}

class Document
{
    public string Number { get; }

    public Document(string number) => Number = number;
}

class Invoice : Document, IPrintable
{
    private readonly decimal _total;

    public Invoice(string number, decimal total) : base(number) => _total = total;

    public void Print() => Console.WriteLine($"рахунок {Number}: {_total} грн");
}

class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;
}

class Student : Person, IPrintable
{
    private readonly string _group;

    public Student(string name, string group) : base(name) => _group = group;

    public void Print() => Console.WriteLine($"квиток: {Name}, {_group}");
}
