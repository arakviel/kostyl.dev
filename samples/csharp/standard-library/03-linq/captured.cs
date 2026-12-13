// Запит читає змінні під час перебору, а не під час створення
int[] numbers = [1, 2, 3, 4, 5];
int limit = 2;

IEnumerable<int> query = numbers.Where(n => n > limit);
List<int> snapshot = numbers.Where(n => n > limit).ToList();

limit = 4;

Console.WriteLine($"запит:  {string.Join(" ", query)}");
Console.WriteLine($"список: {string.Join(" ", snapshot)}");
