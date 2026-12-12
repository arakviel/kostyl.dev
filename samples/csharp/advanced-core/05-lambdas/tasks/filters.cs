// Три правила для одного списку
List<int> numbers = [3, 8, -5, 12, 7, 0];

Console.WriteLine(string.Join(" ", numbers.FindAll(n => n % 2 == 0)));
Console.WriteLine(string.Join(" ", numbers.FindAll(n => n > 5)));
Console.WriteLine(string.Join(" ", numbers.ConvertAll(n => n * n)));
