// Знижка за властивостями кошика
Cart[] carts =
[
    new(2500, true, "Київ"),
    new(2500, false, "Львів"),
    new(300, true, "Одеса"),
    new(0, false, "Київ")
];

foreach (Cart cart in carts)
{
    int discount = cart switch
    {
        { Total: 0 } => 0,
        { Total: > 1000, Member: true } => 15,
        { Total: > 1000 } => 10,
        { Member: true } => 5,
        _ => 0
    };

    Console.WriteLine($"{cart.Total} грн, {cart.City}: {discount}%");
}

record Cart(int Total, bool Member, string City);
