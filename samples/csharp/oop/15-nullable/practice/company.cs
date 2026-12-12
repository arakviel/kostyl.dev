Employee head = new Employee("Ганна", null);
Employee lead = new Employee("Борис", head);
Employee junior = new Employee("Віра", lead);

Console.WriteLine(Chain(junior));
Console.WriteLine(Chain(head));
Console.WriteLine($"керівників над Вірою: {Level(junior)}");

for (Employee? boss = junior.Manager; boss is not null; boss = boss.Manager)
{
    boss.Bonus += 100;
}

junior.Manager?.Manager?.Bonus += 50;
head.Manager?.Bonus += 1000;

Console.WriteLine($"{lead.Name}: {lead.Bonus}");
Console.WriteLine($"{head.Name}: {head.Bonus}");

string Chain(Employee start)
{
    string text = start.Name;

    for (Employee? boss = start.Manager; boss is not null; boss = boss.Manager)
    {
        text += $" -> {boss.Name}";
    }

    return text;
}

int Level(Employee employee) => employee.Manager is null ? 0 : Level(employee.Manager) + 1;

class Employee
{
    public Employee(string name, Employee? manager)
    {
        Name = name;
        Manager = manager;
    }

    public string Name { get; }

    public Employee? Manager { get; }

    public decimal Bonus { get; set; }
}
