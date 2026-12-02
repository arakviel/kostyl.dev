// CS0160: попередній catch уже перехоплює всі винятки цього типу
try
{
    int.Parse("x");
}
catch (Exception)
{
    Console.WriteLine("будь-який");
}
catch (FormatException)
{
    Console.WriteLine("формат");
}
