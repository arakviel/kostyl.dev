// Практичне завдання 1: склад на Dictionary<string, int>
Dictionary<string, int> stock = [];
string[] commands =
[
    "додати яблука 10", "додати груші 4", "додати яблука 5",
    "забрати груші 3", "забрати груші 9", "забрати манго 1", "додати слива -2", "звіт",
];

foreach (string command in commands)
{
    string[] p = command.Split(' ');
    switch (p[0])
    {
        case "додати" when int.TryParse(p[2], out int n) && n > 0:
            stock[p[1]] = stock.GetValueOrDefault(p[1]) + n;
            Console.WriteLine($"{command}: тепер {stock[p[1]]}");
            break;
        case "забрати" when int.TryParse(p[2], out int m) && m > 0:
            if (!stock.TryGetValue(p[1], out int have))
            {
                Console.WriteLine($"{command}: товару немає");
            }
            else if (have < m)
            {
                Console.WriteLine($"{command}: на складі лише {have}");
            }
            else if (have == m)
            {
                stock.Remove(p[1]);
                Console.WriteLine($"{command}: товар закінчився");
            }
            else
            {
                stock[p[1]] = have - m;
                Console.WriteLine($"{command}: лишилось {stock[p[1]]}");
            }
            break;
        case "звіт":
            List<string> names = new List<string>(stock.Keys);
            names.Sort();
            foreach (string name in names)
            {
                Console.WriteLine($"  {name}: {stock[name]}");
            }
            break;
        default:
            Console.WriteLine($"{command}: неправильна команда");
            break;
    }
}
