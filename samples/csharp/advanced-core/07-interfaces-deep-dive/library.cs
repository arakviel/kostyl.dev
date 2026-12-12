// Явна реалізація в бібліотеці .NET: масив як IList
int[] numbers = [1, 2, 3];
IList<int> list = numbers;

Console.WriteLine($"елементів: {list.Count}");

try
{
    list.Add(4);
}
catch (NotSupportedException error)
{
    Console.WriteLine(error.Message);
}

IConvertible value = 42;
Console.WriteLine(value.ToInt64(null) + 1);
