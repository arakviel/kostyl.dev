string[] inputs = ["45%", "100", " 7 % ", "101%", "abc", "", "-5%"];
foreach (string input in inputs)
{
    if (TryParsePercent(input, out int percent))
        Console.WriteLine($"[{input}] → {percent}");
    else
        Console.WriteLine($"[{input}] → помилка, percent = {percent}");
}

// приймає число від 0 до 100 з необов'язковим знаком %
static bool TryParsePercent(string text, out int percent)
{
    percent = 0;
    string trimmed = text.Trim().TrimEnd('%').Trim();
    if (!int.TryParse(trimmed, out int value))
        return false;
    if (value is < 0 or > 100)
        return false;
    percent = value;
    return true;
}
