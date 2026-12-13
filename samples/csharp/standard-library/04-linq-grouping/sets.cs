// Операції над множинами для послідовностей
int[] first = [1, 2, 2, 3, 4];
int[] second = [3, 4, 4, 5];

Print("Distinct", first.Distinct());
Print("Union", first.Union(second));
Print("Intersect", first.Intersect(second));
Print("Except", first.Except(second));
Print("Concat", first.Concat(second));

Console.WriteLine(first.Distinct().SequenceEqual([1, 2, 3, 4]));
Console.WriteLine(first.Distinct().SequenceEqual([4, 3, 2, 1]));

static void Print(string title, IEnumerable<int> items) =>
    Console.WriteLine($"{title,-10} {string.Join(" ", items)}");
