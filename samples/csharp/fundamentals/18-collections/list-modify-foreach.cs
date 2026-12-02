// Зміна List<T> під час foreach кидає InvalidOperationException
List<int> numbers = [1, 2, 3, 4, 5, 6];

try
{
    foreach (int n in numbers)
    {
        if (n % 2 == 0)
        {
            numbers.Remove(n);
        }
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine($"після спроби: {string.Join(", ", numbers)}");

// Варіант 1: цикл for у зворотному порядку
numbers = [1, 2, 3, 4, 5, 6];
for (int i = numbers.Count - 1; i >= 0; i--)
{
    if (numbers[i] % 2 == 0)
    {
        numbers.RemoveAt(i);
    }
}
Console.WriteLine($"for назад: {string.Join(", ", numbers)}");

// Варіант 2: зібрати потрібні елементи в новий список
numbers = [1, 2, 3, 4, 5, 6];
List<int> odds = [];
foreach (int n in numbers)
{
    if (n % 2 != 0)
    {
        odds.Add(n);
    }
}
Console.WriteLine($"новий список: {string.Join(", ", odds)}");
