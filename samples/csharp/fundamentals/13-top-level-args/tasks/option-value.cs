foreach (string arg in args)
{
    string[] parts = arg.Split('=', 2);
    if (parts.Length == 2 && parts[0].StartsWith("--"))
        Console.WriteLine($"опція {parts[0][2..]} має значення [{parts[1]}]");
    else
        Console.WriteLine($"[{arg}] — не опція зі значенням");
}
