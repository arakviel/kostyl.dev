// Анонімний метод — запис, що з'явився до лямбд (C# 2)
List<int> numbers = [4, -2, 7, 0, 10];

List<int> positive = numbers.FindAll(delegate (int number) { return number > 0; });
Console.WriteLine(string.Join(" ", positive));

// без списку параметрів підходить для будь-якої їх кількості
Action<int, string> ignore = delegate { Console.WriteLine("параметри не потрібні"); };
ignore(1, "два");
