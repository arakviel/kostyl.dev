// Ціна квитка за віком
int[] ages = [3, 12, 30, 70, -1];

foreach (int age in ages)
{
    string price = age switch
    {
        < 0 or > 120 => "помилка віку",
        < 6 => "безкоштовно",
        < 18 or >= 65 => "50 грн",
        _ => "100 грн"
    };

    Console.WriteLine($"{age}: {price}");
}
