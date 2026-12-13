// Метод з yield виконується шматками: від одного yield return до наступного
IEnumerable<int> numbers = Generate();

Console.WriteLine("послідовність отримано");

foreach (int number in numbers)
{
    Console.WriteLine($"  отримано {number}");
}

static IEnumerable<int> Generate()
{
    Console.WriteLine("до першого");
    yield return 1;
    Console.WriteLine("між першим і другим");
    yield return 2;
    Console.WriteLine("після другого");
}
