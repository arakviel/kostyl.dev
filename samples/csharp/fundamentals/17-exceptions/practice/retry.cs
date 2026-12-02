// Практичне завдання 2: повтор операції, яка перші failures разів падає
int calls = 0;
int result = Retry(attempts: 4, failures: 2, ref calls);
Console.WriteLine($"результат {result} після {calls} спроб");

int brokenCalls = 0;
try
{
    Retry(attempts: 3, failures: 99, ref brokenCalls);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"здалися: {ex.Message}; причина: {ex.InnerException!.Message}");
}

static int Retry(int attempts, int failures, ref int calls)
{
    for (int attempt = 1; ; attempt++)
    {
        try
        {
            return Flaky(ref calls, failures);
        }
        catch (TimeoutException ex) when (attempt < attempts)
        {
            Console.WriteLine($"  спроба {attempt} невдала: {ex.Message}");
        }
        catch (TimeoutException ex)
        {
            throw new InvalidOperationException($"{attempts} спроб невдало", ex);
        }
        finally
        {
            Console.WriteLine($"  спроба {attempt} завершена");
        }
    }
}

// Перші failures викликів кидає TimeoutException, потім повертає 42
static int Flaky(ref int calls, int failures)
{
    calls++;
    if (calls <= failures)
    {
        throw new TimeoutException($"сервер не відповів (виклик {calls})");
    }
    return 42;
}
