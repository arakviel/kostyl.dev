// Aggregate: накопичення власною функцією
int[] numbers = [2, 3, 4];

int product = numbers.Aggregate(1, (total, next) =>
{
    Console.WriteLine($"{total} * {next}");
    return total * next;
});

Console.WriteLine($"добуток: {product}");

string[] words = ["кіт", "гіпопотам", "лис"];

string longest = words.Aggregate((best, word) => word.Length > best.Length ? word : best);
Console.WriteLine($"найдовше: {longest}");

var stats = numbers.Aggregate(
    (Count: 0, Sum: 0),
    (state, n) => (state.Count + 1, state.Sum + n),
    state => $"{state.Sum} за {state.Count}");

Console.WriteLine(stats);

int[] empty = [];
Console.WriteLine(empty.Aggregate(100, (a, b) => a + b));

try
{
    empty.Aggregate((a, b) => a + b);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}
