// Спільний базовий тип дає один catch на всю підсистему
for (int order = 1; order <= 3; order++)
{
    try
    {
        Pay(order);
    }
    catch (CardExpiredException ex)
    {
        Console.WriteLine($"{order}: оновіть картку, {ex.Message}");
    }
    catch (PaymentException ex)
    {
        Console.WriteLine($"{order}: платіж не пройшов, {ex.Message}");
    }
}

static void Pay(int order)
{
    if (order == 1) throw new CardExpiredException("строк минув у 12/25");
    if (order == 2) throw new LimitExceededException("ліміт 5000 грн");

    Console.WriteLine($"{order}: оплачено");
}

class PaymentException : Exception
{
    public PaymentException(string message) : base(message) { }
}

class CardExpiredException : PaymentException
{
    public CardExpiredException(string message) : base(message) { }
}

class LimitExceededException : PaymentException
{
    public LimitExceededException(string message) : base(message) { }
}
