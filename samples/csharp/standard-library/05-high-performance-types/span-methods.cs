// Операції над span працюють прямо в тій самій пам'яті
int[] data = [5, 3, 9, 1, 7, 2];
Span<int> part = data.AsSpan(1, 4);

part.Sort();
Console.WriteLine($"Sort частини: {string.Join(" ", data)}");

part.Reverse();
Console.WriteLine($"Reverse:      {string.Join(" ", data)}");

part.Fill(0);
Console.WriteLine($"Fill:         {string.Join(" ", data)}");

Span<int> copy = stackalloc int[6];
data.CopyTo(copy);
data[0] = 100;
Console.WriteLine($"копія[0] = {copy[0]}, data[0] = {data[0]}");

Console.WriteLine($"IndexOf(2) = {copy.IndexOf(2)}, Contains(5) = {copy.Contains(5)}");
Console.WriteLine($"SequenceEqual: {copy.SequenceEqual(data)}");

ReadOnlySpan<char> text = "  Київ, Україна  ";
ReadOnlySpan<char> trimmed = text.Trim();
Console.WriteLine($"[{trimmed}] {trimmed.Length}");
Console.WriteLine(trimmed.StartsWith("київ", StringComparison.OrdinalIgnoreCase));
Console.WriteLine(trimmed[(trimmed.IndexOf(',') + 1)..].Trim().ToString());
