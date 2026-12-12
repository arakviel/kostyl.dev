// Відомість: нарахування залежить від типу працівника
Employee[] staff =
[
    new Employee("Ірина", 20000),
    new Manager("Павло", 30000, 5000),
    new Seller("Марта", 15000, 120000),
];
decimal total = 0;

foreach (Employee employee in staff)
{
    decimal pay = employee.Pay();
    Console.WriteLine($"{employee}: {pay:F0} грн");
    total += pay;
}

Console.WriteLine($"разом: {total:F0} грн");

class Employee
{
    public string Name { get; }

    public decimal Salary { get; }

    public Employee(string name, decimal salary)
    {
        Name = name;
        Salary = salary;
    }

    public virtual string Position => "працівник";

    public virtual decimal Pay() => Salary;

    public override string ToString() => $"{Name} ({Position})";
}

class Manager : Employee
{
    private readonly decimal _bonus;

    public Manager(string name, decimal salary, decimal bonus) : base(name, salary) => _bonus = bonus;

    public override string Position => "керівник";

    public override decimal Pay() => base.Pay() + _bonus;
}

class Seller : Employee
{
    private readonly decimal _sales;

    public Seller(string name, decimal salary, decimal sales) : base(name, salary) => _sales = sales;

    public override string Position => "продавець";

    public override decimal Pay() => base.Pay() + _sales * 0.05m;
}
