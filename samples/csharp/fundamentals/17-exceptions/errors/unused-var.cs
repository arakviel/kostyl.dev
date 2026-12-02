// CS0168: змінну винятку оголошено, але не використано (попередження)
try
{
    int.Parse("x");
}
catch (FormatException ex)
{
    Console.WriteLine("формат");
}
