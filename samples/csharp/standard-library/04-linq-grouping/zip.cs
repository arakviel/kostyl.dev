// Zip поєднує за позицією, а не за ключем
string[] names = ["Олена", "Богдан", "Ірина"];
int[] scores = [91, 68];

foreach (var (name, score) in names.Zip(scores))
{
    Console.WriteLine($"{name}: {score}");
}

Console.WriteLine(string.Join(", ", names.Zip(scores, (name, score) => $"{name} {score}")));
Console.WriteLine(string.Join(" ", scores.Prepend(100).Append(0)));

int[] none = [];
Console.WriteLine(string.Join(" ", none.DefaultIfEmpty(-1)));
Console.WriteLine(string.Join(" ", scores.DefaultIfEmpty(-1)));
