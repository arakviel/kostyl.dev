// Як словник порівнює ключі: за замовчуванням і з окремим comparer
Dictionary<string, int> d = new() { ["Олена"] = 1 };
Console.WriteLine($"за замовчуванням: ContainsKey(\"олена\") = {d.ContainsKey("олена")}");

Dictionary<string, int> ci = new(StringComparer.OrdinalIgnoreCase) { ["Олена"] = 1 };
Console.WriteLine($"OrdinalIgnoreCase: ContainsKey(\"олена\") = {ci.ContainsKey("олена")}");
ci["ОЛЕНА"] = 5;
Console.WriteLine($"ключ «ОЛЕНА» перезаписав той самий запис: Count = {ci.Count}, значення = {ci["Олена"]}");

// кортеж як складений ключ
Dictionary<(int Row, int Col), char> board = new()
{
    [(0, 0)] = 'X',
    [(1, 1)] = 'O',
};
Console.WriteLine($"board[(1, 1)] = {board[(1, 1)]}, є (2, 2): {board.ContainsKey((2, 2))}");

// масиви як ключі порівнюються за посиланням
Dictionary<int[], string> arrays = new() { [new[] { 1, 2 }] = "a" };
Console.WriteLine($"масив як ключ: ContainsKey(new[] {{ 1, 2 }}) = {arrays.ContainsKey(new[] { 1, 2 })}");
