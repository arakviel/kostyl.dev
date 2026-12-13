// Скільки разів викликається умова
int checks = 0;
int[] numbers = [4, 9, 2, 7, 5];

IEnumerable<int> big = numbers.Where(n =>
{
    checks++;
    return n > 3;
});

Report("запит створено");

if (big.Any())
{
    Report("після Any");
}

Console.WriteLine($"Count: {big.Count()}");
Report("після Count");

Console.WriteLine($"First: {big.First()}");
Report("після First");

void Report(string title) => Console.WriteLine($"{title}: {checks}");
