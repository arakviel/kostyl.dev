static string Greet(string name, string greeting = "Привіт") => $"{greeting}, {name}";
Console.WriteLine(Greet("Олена", text: "Вітаю"));
