// Типові винятки Dictionary
string[] titles =
[
    "d[\"b\"] (немає ключа)",
    "d.Add(\"a\", 2) (ключ є)",
    "d[null] (null-ключ)",
    "foreach + d.Add",
];

for (int i = 0; i < titles.Length; i++)
{
    try
    {
        Console.WriteLine($"{titles[i],-26} -> {Run(i)}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{titles[i],-26} -> {ex.GetType().Name}: {ex.Message.ReplaceLineEndings(" ")}");
    }
}

// Виконує помилку з номером number над свіжим словником
static int Run(int number)
{
    Dictionary<string, int> d = new() { ["a"] = 1 };
    switch (number)
    {
        case 0:
            return d["b"];
        case 1:
            d.Add("a", 2);
            return 0;
        case 2:
            return d[null!];
        default:
            foreach (var pair in d)
            {
                d.Add("z" + pair.Key, 0);
            }
            return 0;
    }
}
