// [Obsolete]: компілятор попереджає тих, хто викликає старий метод
Price.Total(100);
Price.TotalWithTax(100, 0.2m);

static class Price
{
    [Obsolete("Використовуйте TotalWithTax")]
    public static decimal Total(decimal value) => value;

    public static decimal TotalWithTax(decimal value, decimal tax) => value * (1 + tax);
}
