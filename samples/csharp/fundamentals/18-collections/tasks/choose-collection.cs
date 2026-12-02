// Практичне завдання 4 (в): унікальні IP-адреси у HashSet
HashSet<string> ips = [];
foreach (string ip in new[] { "10.0.0.1", "10.0.0.2", "10.0.0.1" }) ips.Add(ip);
Console.WriteLine($"різних адрес: {ips.Count}");
