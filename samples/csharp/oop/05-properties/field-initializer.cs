// Початкове значення властивості записується прямо в поле, минаючи set
Console.WriteLine("створення об'єкта:");
Badge badge = new Badge();
Console.WriteLine($"Code = [{badge.Code}]");

Console.WriteLine("присвоєння:");
badge.Code = "  b-7  ";
Console.WriteLine($"Code = [{badge.Code}]");

class Badge
{
    public string Code
    {
        get;
        set
        {
            Console.WriteLine("  set виконується");
            field = value.Trim();
        }
    } = "  A-000  ";
}
