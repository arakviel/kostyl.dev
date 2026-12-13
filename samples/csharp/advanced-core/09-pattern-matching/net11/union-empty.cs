// Значення default не містить жодного з типів
Id empty = default;

Console.WriteLine(empty switch
{
    int number => $"число {number}",
    string code => $"код {code}"
});

union Id(int, string);
