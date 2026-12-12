// Проміжний абстрактний клас реалізує частину членів і лишає решту нащадкам
Employee[] staff = [new Developer("Ірина", 40000), new Tutor("Павло", 12, 300)];

foreach (Employee employee in staff)
{
    Console.WriteLine($"{employee.Name}: {employee.Position}, {employee.Pay():F0} грн");
}

abstract class Employee
{
    public string Name { get; }

    protected Employee(string name) => Name = name;

    public abstract string Position { get; }

    public abstract decimal Pay();
}

abstract class Salaried : Employee
{
    private readonly decimal _salary;

    protected Salaried(string name, decimal salary) : base(name) => _salary = salary;

    public override decimal Pay() => _salary;
}

class Developer : Salaried
{
    public Developer(string name, decimal salary) : base(name, salary) { }

    public override string Position => "розробник";
}

class Tutor : Employee
{
    private readonly int _hours;
    private readonly decimal _rate;

    public Tutor(string name, int hours, decimal rate) : base(name)
    {
        _hours = hours;
        _rate = rate;
    }

    public override string Position => "репетитор";

    public override decimal Pay() => _hours * _rate;
}
