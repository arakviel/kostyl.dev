// CS0157: з finally не можна вийти через return
Console.WriteLine(Get());

static int Get()
{
    try
    {
        return 1;
    }
    finally
    {
        return 2;
    }
}
