// Без спільного типу доводиться перелічувати всі класи, які вміють друкуватися
object[] queue = [new Invoice("А-17", 1200), new Student("Олена", "ІПЗ-21")];

foreach (object item in queue)
{
    if (item is Invoice invoice)
    {
        invoice.Print();
    }
    else if (item is Student student)
    {
        student.Print();
    }
}

class Document
{
    public string Number { get; }

    public Document(string number) => Number = number;
}

class Invoice : Document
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

class Student : Person
{
    private readonly string _group;

    public Student(string name, string group) : base(name) => _group = group;

    public void Print() => Console.WriteLine($"квиток: {Name}, {_group}");
}
