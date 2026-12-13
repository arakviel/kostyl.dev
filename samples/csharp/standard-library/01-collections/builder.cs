// Builder: багато змін без проміжних копій
using System.Collections.Immutable;

ImmutableList<int>.Builder builder = ImmutableList.CreateBuilder<int>();

for (int i = 1; i <= 5; i++)
{
    builder.Add(i * i);
}

ImmutableList<int> squares = builder.ToImmutable();
builder.Add(36);

Console.WriteLine($"squares: {string.Join(", ", squares)}");
Console.WriteLine($"builder: {string.Join(", ", builder)}");

ImmutableArray<int> array = [3, 1, 2];
ImmutableArray<int> sorted = array.Sort();
Console.WriteLine($"{string.Join(", ", array)} -> {string.Join(", ", sorted)}");

ImmutableArray<int> missing = default;
Console.WriteLine($"IsDefault: {missing.IsDefault}");

try
{
    Console.WriteLine(missing.Length);
}
catch (NullReferenceException)
{
    Console.WriteLine("Length на default ImmutableArray кидає NullReferenceException");
}
