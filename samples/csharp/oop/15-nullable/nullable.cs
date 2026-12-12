// int? — це всі значення int і ще одне: null, «значення немає»
int?[] week = [2, -1, null, -3, -1];

int sum = 0;
int days = 0;
foreach (int? temperature in week)
{
    if (temperature.HasValue)
    {
        sum += temperature.Value;
        days++;
    }
}

Console.WriteLine($"днів із даними: {days}");
Console.WriteLine($"середня: {(double)sum / days}");
