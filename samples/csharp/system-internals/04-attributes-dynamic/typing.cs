// var, object і dynamic
#:property PublishAot=false

var inferred = "текст";
object boxed = "текст";
dynamic anything = "текст";

Console.WriteLine(inferred.Length);
Console.WriteLine(((string)boxed).Length);
Console.WriteLine(anything.Length);

anything = 42;
Console.WriteLine($"{anything + 1} ({anything.GetType().Name})");

anything = new List<int> { 1, 2, 3 };
Console.WriteLine($"{anything.Count} ({anything.GetType().Name})");

var result = anything[0] + 10;
Console.WriteLine($"{result} ({result.GetType().Name})");
