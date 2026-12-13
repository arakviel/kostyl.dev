// Камінь, ножиці, папір
(Hand, Hand)[] rounds = [(Hand.Rock, Hand.Scissors), (Hand.Rock, Hand.Paper), (Hand.Paper, Hand.Paper)];

foreach (var (first, second) in rounds)
{
    string result = (first, second) switch
    {
        _ when first == second => "нічия",
        (Hand.Rock, Hand.Scissors) or (Hand.Scissors, Hand.Paper) or (Hand.Paper, Hand.Rock) => "виграв перший",
        _ => "виграв другий"
    };

    Console.WriteLine($"{first} проти {second}: {result}");
}

enum Hand { Rock, Paper, Scissors }
