// Поглиблений розділ: необов'язкові та іменовані параметри
Console.WriteLine(Greet("Олена"));
Console.WriteLine(Greet("Олена", "Добрий день"));
Console.WriteLine(Greet("Олена", punctuation: "?"));
Console.WriteLine(Greet(punctuation: ".", name: "Тарас"));
Console.WriteLine(Greet(greeting: "Вітаю", name: "Ірина"));

static string Greet(string name, string greeting = "Привіт", string punctuation = "!") =>
    $"{greeting}, {name}{punctuation}";
