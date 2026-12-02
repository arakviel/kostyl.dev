// Пріоритет: аргумент --name, потім змінна GREET_NAME, потім значення за замовчуванням.
string name = "світ";
string source = "за замовчуванням";

string? fromEnv = Environment.GetEnvironmentVariable("GREET_NAME");
if (!string.IsNullOrWhiteSpace(fromEnv))
{
    name = fromEnv;
    source = "змінна GREET_NAME";
}

int at = Array.IndexOf(args, "--name");
if (at >= 0 && at + 1 < args.Length)
{
    name = args[at + 1];
    source = "аргумент --name";
}

Console.WriteLine($"Привіт, {name}! (джерело: {source})");
