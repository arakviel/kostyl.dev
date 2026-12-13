// Перший перебір отримує той самий об'єкт, другий — новий
IEnumerable<int> items = Numbers();

IEnumerator<int> first = items.GetEnumerator();
IEnumerator<int> second = items.GetEnumerator();

Console.WriteLine(items.GetType().Name);
Console.WriteLine($"перший: {ReferenceEquals(items, first)}, другий: {ReferenceEquals(items, second)}");

static IEnumerable<int> Numbers()
{
    yield return 10;
    yield return 20;
}
