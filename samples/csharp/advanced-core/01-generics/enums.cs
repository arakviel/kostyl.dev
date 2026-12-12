// struct, Enum: метод лише для переліків
PrintAll<Priority>();

Priority chosen = Parse<Priority>("high");
Console.WriteLine($"обрано: {chosen}");

static void PrintAll<T>() where T : struct, Enum
{
    foreach (T value in Enum.GetValues<T>())
    {
        Console.WriteLine($"{Convert.ToInt32(value)} — {value}");
    }
}

static T Parse<T>(string text) where T : struct, Enum =>
    Enum.Parse<T>(text, ignoreCase: true);

enum Priority
{
    Low = 1,
    Normal = 5,
    High = 10,
}
