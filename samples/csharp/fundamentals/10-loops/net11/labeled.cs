// C# 15: break і continue з міткою циклу
int checks = 0;

search:
for (int a = 1; a <= 9; a++)
{
    for (int b = 1; b <= 9; b++)
    {
        checks++;
        if (a * b == 24 && a + b == 10)
        {
            Console.WriteLine($"break search: {a} × {b}");
            break search;
        }
    }
}

Console.WriteLine($"перевірок {checks}");

rows:
for (int row = 1; row <= 4; row++)
{
    for (int column = 1; column <= 4; column++)
    {
        if (column > row)
        {
            continue rows;
        }

        Console.Write($"{row}{column} ");
    }

    Console.Write("| ");
}

Console.WriteLine();

string[] commands = ["add", "quit", "add"];

reading:
foreach (string command in commands)
{
    switch (command)
    {
        case "quit":
            break reading;
        default:
            Console.WriteLine(command);
            break;
    }
}

Console.WriteLine("кінець");
