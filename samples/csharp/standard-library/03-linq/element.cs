// Оператори, що повертають один елемент
int[] numbers = [10, 25, 40, 55];

Console.WriteLine(numbers.First());
Console.WriteLine(numbers.First(n => n > 20));
Console.WriteLine(numbers.Last());
Console.WriteLine(numbers.Single(n => n % 10 == 5 && n < 40));
Console.WriteLine(numbers.ElementAt(2));
Console.WriteLine(numbers.ElementAt(^1));

Console.WriteLine(numbers.FirstOrDefault(n => n > 100));
Console.WriteLine(numbers.FirstOrDefault(n => n > 100, -1));

string[] names = ["Олена"];
string? missing = names.FirstOrDefault(name => name.StartsWith('Я'));
Console.WriteLine(missing is null ? "не знайдено" : missing);

foreach (var (index, name) in names.Index())
{
    Console.WriteLine($"{index}: {name}");
}
