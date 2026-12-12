// Відкритий тип і закриті типи під час виконання
Box<int> number = new Box<int>();
Box<string> word = new Box<string>();

Console.WriteLine(number.GetType());
Console.WriteLine(word.GetType());
Console.WriteLine(typeof(Dictionary<string, int>));
Console.WriteLine(typeof(Box<>));

Console.WriteLine($"Box<int> == Box<string>: {number.GetType() == word.GetType()}");
Console.WriteLine($"спільне визначення: {number.GetType().GetGenericTypeDefinition() == typeof(Box<>)}");

class Box<T>
{
}
