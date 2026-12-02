// Після рефакторингу: правила знижки — в одному місці
Show("Ноутбук", 1250.50m);
Show("Мишка", 480m);
Show("Монітор", 1999.99m);

static decimal DiscountRate(decimal price) => price >= 1000 ? 0.10m : 0.05m;

static decimal FinalPrice(decimal price) => Math.Round(price * (1 - DiscountRate(price)), 2);

static void Show(string name, decimal price) => Console.WriteLine($"{name}: {price} → {FinalPrice(price)}");
