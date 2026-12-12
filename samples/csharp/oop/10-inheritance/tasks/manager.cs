// Розв'язок «Спробуйте: керівник»
Manager manager = new Manager("Ірина", 30000m, 5);
Console.WriteLine($"{manager.Name}: {manager.Salary:F0}, у команді {manager.TeamSize}");

class Person
{
    public string Name { get; }

    public Person(string name)
    {
        Name = name;
        Console.WriteLine("створено Person");
    }
}

class Employee : Person
{
    public decimal Salary { get; }

    public Employee(string name, decimal salary) : base(name)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(salary);
        Salary = salary;
        Console.WriteLine("створено Employee");
    }
}

class Manager : Employee
{
    public int TeamSize { get; }

    public Manager(string name, decimal salary, int teamSize) : base(name, salary)
    {
        TeamSize = teamSize;
        Console.WriteLine("створено Manager");
    }
}
