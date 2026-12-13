// var підходить до будь-чого, навіть до null
string? missing = null;

Console.WriteLine($"var: {missing is var any}");
Console.WriteLine($"тип: {missing is string text}");
Console.WriteLine($"{{ }}: {missing is { }}");

int[] counts = [5, 120, 0];

foreach (int count in counts)
{
    string note = Price(count) switch
    {
        0 => "порожнє замовлення",
        var total when total > 1000 => $"велике: {total} грн",
        var total => $"звичайне: {total} грн"
    };

    Console.WriteLine(note);
}

static int Price(int count) => count * 25;
