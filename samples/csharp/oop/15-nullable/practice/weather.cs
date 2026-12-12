Report([null, 3.5, 4.0, null, null, null, -2.5, 1.0, null]);
Console.WriteLine("---");
Report([null, null]);

void Report(double?[] readings)
{
    double? min = null;
    double? max = null;
    int missing = 0;
    int gap = 0;
    int longest = 0;

    foreach (double? reading in readings)
    {
        if (reading is double value)
        {
            gap = 0;

            if (min is null || value < min)
            {
                min = value;
            }

            if (max is null || value > max)
            {
                max = value;
            }
        }
        else
        {
            missing++;
            gap++;
            longest = Math.Max(longest, gap);
        }
    }

    Console.WriteLine(min is null ? "даних немає" : $"мінімум: {min:F1}, максимум: {max:F1}");
    Console.WriteLine($"пропусків: {missing}, найдовша перерва: {longest}");
}
