// Шаблони відношення: числа, символи, decimal і переліки
int[] temperatures = [-12, 0, 18, 33];

foreach (int t in temperatures)
{
    string weather = t switch
    {
        < 0 => "мороз",
        < 10 => "прохолодно",
        < 25 => "тепло",
        _ => "спека"
    };

    Console.WriteLine($"{t,3}: {weather}");
}

char letter = 'ї';
decimal price = 199.99m;
Level level = Level.Middle;

Console.WriteLine(letter is >= 'а' and <= 'я');
Console.WriteLine(letter is >= 'а' and <= 'я' or 'є' or 'і' or 'ї' or 'ґ');
Console.WriteLine(price is > 0 and <= 500);
Console.WriteLine(level is >= Level.Middle);

enum Level { Junior, Middle, Senior }
