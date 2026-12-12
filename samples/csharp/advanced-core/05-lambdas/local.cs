// Рекурсія: локальна функція проти лямбди
Func<int, int> factorial = null!;
factorial = n => n <= 1 ? 1 : n * factorial(n - 1);

Func<int, int> saved = factorial;
Console.WriteLine(saved(5));

factorial = n => 0;
Console.WriteLine(saved(5));

Console.WriteLine(Factorial(5));
Console.WriteLine($"{First([1, 2])} {First(["а", "б"])}");

static int Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);

static T First<T>(T[] items) => items[0];
