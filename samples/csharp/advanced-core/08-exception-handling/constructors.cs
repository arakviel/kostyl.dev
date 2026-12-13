// Три стандартні конструктори власного винятку
Exception[] errors =
[
    new PaymentException(),
    new PaymentException("платіж відхилено"),
    new PaymentException("платіж відхилено", new TimeoutException("банк мовчить"))
];

foreach (Exception error in errors)
{
    Console.WriteLine($"{error.Message} | причина: {error.InnerException?.Message ?? "немає"}");
}

class PaymentException : Exception
{
    public PaymentException() { }

    public PaymentException(string message) : base(message) { }

    public PaymentException(string message, Exception inner) : base(message, inner) { }
}
