// Знімки кошика: кожна версія лишається доступною
using System.Collections.Immutable;

Stack<ImmutableList<string>> versions = new();
ImmutableList<string> cart = [];

foreach (string product in new[] { "хліб", "молоко", "сир" })
{
    versions.Push(cart);
    cart = cart.Add(product);
}

Console.WriteLine($"зараз: {string.Join(", ", cart)}");

while (versions.TryPop(out ImmutableList<string>? previous))
{
    Console.WriteLine($"було: [{string.Join(", ", previous)}]");
}
