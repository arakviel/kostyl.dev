if (Array.IndexOf(args, "ok") >= 0)
{
    Console.WriteLine("знайдено ok");
    return 0;
}
Console.Error.WriteLine("ok не передано");
return 1;
