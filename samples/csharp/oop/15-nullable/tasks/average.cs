Print(Average([10, null, 8, null, 12]));
Print(Average([null, null]));

double? Average(int?[] grades)
{
    int sum = 0;
    int count = 0;

    foreach (int? grade in grades)
    {
        if (grade is int value)
        {
            sum += value;
            count++;
        }
    }

    if (count == 0)
    {
        return null;
    }

    return (double)sum / count;
}

void Print(double? average) => Console.WriteLine(average?.ToString() ?? "оцінок немає");
