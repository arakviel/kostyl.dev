// Значення й базовий тип можна задати явно
Console.WriteLine($"{(int)HttpCode.Ok} {(int)HttpCode.Created} {(int)HttpCode.NotFound}");
Console.WriteLine($"{(byte)Priority.Low} {(byte)Priority.High}");
Console.WriteLine($"{sizeof(HttpCode)} Б і {sizeof(Priority)} Б");

enum HttpCode
{
    Ok = 200,
    Created,
    NotFound = 404
}

enum Priority : byte
{
    Low = 1,
    Normal,
    High
}
