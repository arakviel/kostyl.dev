// CS0133: значення const має бути відоме під час компіляції
const int port = int.Parse("80");
const List<int> numbers = [1, 2, 3];

Console.WriteLine(port + numbers.Count);
