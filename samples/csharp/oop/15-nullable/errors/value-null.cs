// .Value без значення кидає виняток під час роботи
int? age = null;
Console.WriteLine("до звернення");
Console.WriteLine(age.Value);
