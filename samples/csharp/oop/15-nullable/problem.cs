// -1 означає «датчик не відповів», але -1 °C — теж справжня температура
const int NoData = -1;
int[] week = [2, -1, NoData, -3, -1]; // пн–пт, у середу датчик мовчав

int sum = 0;
int days = 0;
foreach (int temperature in week)
{
    if (temperature != NoData)
    {
        sum += temperature;
        days++;
    }
}

Console.WriteLine($"днів із даними: {days}");
Console.WriteLine($"середня: {(double)sum / days}");
