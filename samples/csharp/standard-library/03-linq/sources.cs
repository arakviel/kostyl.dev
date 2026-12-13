// Послідовності без колекції
Console.WriteLine(string.Join(" ", Enumerable.Range(1, 5)));
Console.WriteLine(string.Join(" ", Enumerable.Repeat("ха", 3)));
Console.WriteLine(Enumerable.Empty<int>().Count());
Console.WriteLine(string.Join(" ", Enumerable.Sequence(0, 20, 5)));
Console.WriteLine(string.Join(" ", Enumerable.InfiniteSequence(1, 3).Take(4)));
Console.WriteLine(string.Join(" ", Enumerable.Range(1, 6).Select(n => n * n).Where(n => n % 2 == 1)));
Console.WriteLine(string.Concat("Київ 2026".Where(char.IsLetter).Select(char.ToUpper)));
