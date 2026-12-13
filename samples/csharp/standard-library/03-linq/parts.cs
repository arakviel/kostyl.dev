// Частини послідовності
int[] numbers = [1, 2, 3, 4, 5, 6, 7];

Print("Take(3)", numbers.Take(3));
Print("Skip(3)", numbers.Skip(3));
Print("TakeLast(2)", numbers.TakeLast(2));
Print("SkipLast(2)", numbers.SkipLast(2));
Print("Take(2..5)", numbers.Take(2..5));
Print("TakeWhile", numbers.TakeWhile(n => n != 4));
Print("SkipWhile", numbers.SkipWhile(n => n != 4));
Print("Take(100)", numbers.Take(100));

foreach (int[] chunk in numbers.Chunk(3))
{
    Print("пакет", chunk);
}

int page = 2;
int size = 3;
Print($"сторінка {page}", numbers.Skip((page - 1) * size).Take(size));

static void Print(string title, IEnumerable<int> items) =>
    Console.WriteLine($"{title,-12} {string.Join(" ", items)}");
