// for має одну змінну на всі ітерації, foreach — нову на кожну
Action[] actions = new Action[3];

for (int i = 0; i < 3; i++)
{
    actions[i] = () => Console.Write($"{i} ");
}

Run("for:     ", actions);

for (int i = 0; i < 3; i++)
{
    int copy = i;
    actions[i] = () => Console.Write($"{copy} ");
}

Run("копія:   ", actions);

int index = 0;

foreach (int value in new[] { 0, 1, 2 })
{
    actions[index++] = () => Console.Write($"{value} ");
}

Run("foreach: ", actions);

static void Run(string title, Action[] actions)
{
    Console.Write(title);

    foreach (Action action in actions)
    {
        action();
    }

    Console.WriteLine();
}
