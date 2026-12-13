// Незмінна колекція: кожна «зміна» повертає нову
using System.Collections.Immutable;

ImmutableList<string> first = ["чай", "кава"];
ImmutableList<string> second = first.Add("какао");

first.Add("сік");   // результат не збережено: нічого не сталося

Console.WriteLine($"first:  {string.Join(", ", first)}");
Console.WriteLine($"second: {string.Join(", ", second)}");
Console.WriteLine($"без кави: {string.Join(", ", second.Remove("кава"))}");
Console.WriteLine($"заміна:   {string.Join(", ", first.SetItem(0, "вода"))}");

ImmutableDictionary<string, int> prices = ImmutableDictionary<string, int>.Empty.Add("чай", 30);
ImmutableDictionary<string, int> raised = prices.SetItem("чай", 35);
Console.WriteLine($"ціна була {prices["чай"]}, стала {raised["чай"]}");

try
{
    prices.Add("чай", 40);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
