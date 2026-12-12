// Практичне завдання 2: відомість зарплати
Employee[] staff =
[
    new Employee("Олег", 20000m),
    new Developer("Марія", 30000m, 5000m),
    new Manager("Ірина", 35000m, 4),
];

decimal total = 0;
foreach (Employee employee in staff)
{
    decimal pay = Pay(employee);
    total += pay;
    Console.WriteLine($"{employee.Name}: {pay:F0}");
}
Console.WriteLine($"разом: {total:F0}");

decimal Pay(Employee employee)
{
    if (employee is Developer developer)
    {
        return developer.Salary + developer.Bonus;
    }
    if (employee is Manager manager)
    {
        return manager.Salary + manager.TeamSize * 1000m;
    }
    return employee.Salary;
}

class Employee
{
    public string Name { get; }
    public decimal Salary { get; }

    public Employee(string name, decimal salary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(salary);
        (Name, Salary) = (name, salary);
    }
}

sealed class Developer : Employee
{
    public decimal Bonus { get; }

    public Developer(string name, decimal salary, decimal bonus) : base(name, salary) => Bonus = bonus;
}

sealed class Manager : Employee
{
    public int TeamSize { get; }

    public Manager(string name, decimal salary, int teamSize) : base(name, salary) => TeamSize = teamSize;
}
