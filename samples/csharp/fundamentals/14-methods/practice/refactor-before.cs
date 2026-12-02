// До рефакторингу: однакові обчислення три рази
decimal price1 = 1250.50m;
decimal discount1 = price1 >= 1000 ? 0.10m : 0.05m;
decimal total1 = Math.Round(price1 * (1 - discount1), 2);
Console.WriteLine($"Ноутбук: {price1} → {total1}");

decimal price2 = 480m;
decimal discount2 = price2 >= 1000 ? 0.10m : 0.05m;
decimal total2 = Math.Round(price2 * (1 - discount2), 2);
Console.WriteLine($"Мишка: {price2} → {total2}");

decimal price3 = 1999.99m;
decimal discount3 = price3 >= 1000 ? 0.10m : 0.05m;
decimal total3 = Math.Round(price3 * (1 - discount3), 2);
Console.WriteLine($"Монітор: {price3} → {total3}");
