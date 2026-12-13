// C# 15: шаблони застосовуються до вмісту union
Id[] ids = [5, "A-17", default];

foreach (Id id in ids)
{
    Console.WriteLine(id switch
    {
        int number and > 3 => $"число {number}",
        int => "мале число",
        string code => $"код {code}",
        null => "порожньо"
    });
}

union Id(int, string);
