string[] answers = ["18", "", "abc", "200", "45"];

int sum = 0;
int count = 0;

foreach (string answer in answers)
{
    int? age = ParseAge(answer);
    Console.WriteLine($"[{answer}] -> {age?.ToString() ?? "немає"}");

    if (age is int value)
    {
        sum += value;
        count++;
    }
}

double? average = count == 0 ? null : (double)sum / count;

Console.WriteLine($"відповідей: {count} з {answers.Length}");
Console.WriteLine($"середній вік: {average?.ToString() ?? "немає"}");

int? ParseAge(string text)
{
    if (int.TryParse(text, out int value) && value >= 1 && value <= 120)
    {
        return value;
    }

    return null;
}
