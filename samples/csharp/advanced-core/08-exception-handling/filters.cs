// Фільтр вирішує, чи підходить catch
int[] codes = [200, 404, 429, 500];

foreach (int code in codes)
{
    try
    {
        Request(code);
        Console.WriteLine($"{code}: гаразд");
    }
    catch (ApiException ex) when (ex.Code == 404)
    {
        Console.WriteLine($"{code}: не знайдено");
    }
    catch (ApiException ex) when (ex.Code == 429)
    {
        Console.WriteLine($"{code}: забагато запитів");
    }
    catch (ApiException ex)
    {
        Console.WriteLine($"{code}: {ex.Message}");
    }
}

static void Request(int code)
{
    if (code != 200)
    {
        throw new ApiException(code);
    }
}

class ApiException : Exception
{
    public ApiException(int code) : base($"код відповіді {code}") => Code = code;

    public int Code { get; }
}
