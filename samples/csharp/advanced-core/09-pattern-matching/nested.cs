// Вкладені та розширені шаблони властивостей
Order[] orders =
[
    new(1, new Customer("Олена", new Address("Київ", "UA")), 1500),
    new(2, new Customer("Jan", new Address("Kraków", "PL")), 300),
    new(3, new Customer("Петро", null), 90),
    new(4, null, 10)
];

foreach (Order order in orders)
{
    string delivery = order switch
    {
        { Customer: null } => "немає клієнта",
        { Customer.Address: null } => "немає адреси",
        { Customer.Address.Country: not "UA" } => "міжнародна доставка",
        { Customer: { Address: { City: "Київ" } }, Total: > 1000 } => "кур'єр безкоштовно",
        _ => "пошта"
    };

    Console.WriteLine($"{order.Id}: {delivery}");
}

record Address(string City, string Country);

record Customer(string Name, Address? Address);

record Order(int Id, Customer? Customer, int Total);
