Cart cart = new Cart();
cart.Add(new Product("Клавіатура", 1250m));
cart.Add(new Product("Миша", 480m));
Console.WriteLine($"товарів: {cart.Count}, разом: {cart.Total:F2} грн");
Console.WriteLine(typeof(Product).FullName);
Console.WriteLine(typeof(Cart).FullName);
