// HashSet<T>: унікальні елементи, Add повертає bool
HashSet<int> seen = [];
int[] input = [3, 1, 3, 2, 1, 5, 3];

foreach (int n in input)
{
    bool isNew = seen.Add(n);
    Console.WriteLine($"Add({n}) = {isNew}");
}
Console.WriteLine($"унікальні: {string.Join(", ", seen)} (Count = {seen.Count})");
Console.WriteLine($"Contains(5) = {seen.Contains(5)}, Contains(9) = {seen.Contains(9)}");
Console.WriteLine($"Remove(1) = {seen.Remove(1)}, Remove(1) = {seen.Remove(1)}");

// без дублікатів з масиву одним виразом
HashSet<int> all = new HashSet<int>(input);
int[] unique = new int[all.Count];
all.CopyTo(unique);
Console.WriteLine($"унікальні з масиву: {string.Join(", ", unique)}");
