// Рівень 3. Маленький стековий інтерпретатор
string[] program = ["push 5", "push 3", "add", "print", "push 4", "mul", "print", "pop", "pop", "add", "jump 2"];
List<int> stack = [];

foreach (string line in program)
{
    string[] words = line.Split(' ');

    switch (words)
    {
        case ["push", var text] when int.TryParse(text, out int number):
            stack.Add(number);
            break;

        case ["add" or "mul"] when stack is [.., var left, var right]:
            stack.RemoveRange(stack.Count - 2, 2);
            stack.Add(words[0] == "add" ? left + right : left * right);
            break;

        case ["add" or "mul"]:
            Console.WriteLine("замало чисел");
            break;

        case ["print"] when stack is [.., var top]:
            Console.WriteLine(top);
            break;

        case ["pop"] when stack is [_, ..]:
            stack.RemoveAt(stack.Count - 1);
            break;

        case ["pop"]:
            Console.WriteLine("стек порожній");
            break;

        default:
            Console.WriteLine($"невідома команда: {line}");
            break;
    }
}
