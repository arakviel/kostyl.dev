Order delivery = new Order { Customer = new Customer { Address = new Address("Полтава") } };
Order pickup = new Order { Customer = new Customer() };
Order anonymous = new Order();

Order[] orders = [delivery, pickup, anonymous];

foreach (Order order in orders)
{
    order.Customer?.Discount += 5;

    string city = order.Customer?.Address?.City ?? "місто невідоме";
    Console.WriteLine($"{city}, знижка {order.Customer?.Discount ?? 0}");
}

class Order
{
    public Customer? Customer { get; init; }
}

class Customer
{
    public Address? Address { get; init; }

    public int Discount { get; set; }
}

class Address
{
    public Address(string city) => City = city;

    public string City { get; }
}
