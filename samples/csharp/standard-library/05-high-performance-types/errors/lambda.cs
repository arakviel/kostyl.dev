// Лямбда не може захопити span
Span<int> numbers = stackalloc int[2];

Action print = () => Console.WriteLine(numbers.Length);
