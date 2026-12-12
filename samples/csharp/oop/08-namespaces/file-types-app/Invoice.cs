static class Invoice
{
    public static string Print(decimal total) => Formatter.Format(total);
}

file static class Formatter
{
    public static string Format(decimal total) => $"до сплати: {total:F2} грн";
}
