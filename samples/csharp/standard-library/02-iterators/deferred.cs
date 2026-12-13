// Відкладене виконання: робота відбувається під час перебору і щоразу заново
List<int> source = [1, 2, 3];

IEnumerable<int> doubled = Double(source);
Console.WriteLine("метод викликано, перебору ще не було");

source.Add(4);

Console.WriteLine($"перший:  {string.Join(" ", doubled)}");

source.Add(5);

Console.WriteLine($"другий:  {string.Join(" ", doubled)}");

static IEnumerable<int> Double(List<int> items)
{
    Console.WriteLine("  тіло методу почало виконуватись");

    foreach (int item in items)
    {
        yield return item * 2;
    }
}
