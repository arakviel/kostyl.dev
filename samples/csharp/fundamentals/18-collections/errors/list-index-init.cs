// Індексатор List не додає елементи: виняток під час виконання
List<int> numbers = [];
try
{
    numbers[0] = 5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message.ReplaceLineEndings(" ")}");
}
