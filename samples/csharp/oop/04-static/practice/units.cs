Console.WriteLine($"5 км = {Units.KilometersToMiles(5):F3} миль");
Console.WriteLine($"10 миль = {Units.MilesToKilometers(10):F3} км");
Console.WriteLine($"70 кг = {Units.KilogramsToPounds(70):F1} фунтів");
Console.WriteLine($"150 фунтів = {Units.PoundsToKilograms(150):F1} кг");

try
{
    Units.KilogramsToPounds(-1);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.ParamName} = {ex.ActualValue}");
}

static class Units
{
    private const double KilometersPerMile = 1.609344;
    private const double KilogramsPerPound = 0.45359237;

    public static double KilometersToMiles(double km) => km / KilometersPerMile;

    public static double MilesToKilometers(double miles) => miles * KilometersPerMile;

    public static double KilogramsToPounds(double kg)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(kg);
        return kg / KilogramsPerPound;
    }

    public static double PoundsToKilograms(double pounds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pounds);
        return pounds * KilogramsPerPound;
    }
}
