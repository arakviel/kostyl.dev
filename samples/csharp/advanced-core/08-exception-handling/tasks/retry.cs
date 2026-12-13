// Повторюємо лише тимчасові помилки
Send(2, temporary: true);
Send(2, temporary: false);

static void Send(int failures, bool temporary)
{
    for (int attempt = 1; attempt <= 3; attempt++)
    {
        try
        {
            if (attempt <= failures)
            {
                throw new NetworkException(temporary);
            }

            Console.WriteLine($"надіслано з {attempt} спроби");
            return;
        }
        catch (NetworkException ex) when (ex.Temporary && attempt < 3)
        {
            Console.WriteLine($"спроба {attempt}: повторюємо");
        }
        catch (NetworkException)
        {
            Console.WriteLine($"спроба {attempt}: здаємося");
            return;
        }
    }
}

class NetworkException : Exception
{
    public NetworkException(bool temporary) : base("мережева помилка") => Temporary = temporary;

    public bool Temporary { get; }
}
