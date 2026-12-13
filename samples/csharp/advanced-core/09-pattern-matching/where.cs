// Три місця для шаблонів: is, case і switch-вираз
int score = 82;

if (score is >= 75 and < 90)
{
    Console.WriteLine("is: добре");
}

switch (score)
{
    case >= 90:
        Console.WriteLine("case: відмінно");
        break;
    case >= 75:
        Console.WriteLine("case: добре");
        break;
    default:
        Console.WriteLine("case: треба попрацювати");
        break;
}

string mark = score switch
{
    >= 90 => "відмінно",
    >= 75 => "добре",
    _ => "треба попрацювати"
};

Console.WriteLine($"switch-вираз: {mark}");
