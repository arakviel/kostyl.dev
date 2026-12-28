using System.Text;

public static class Reports
{
    // Дві типові помилки: пошук перебором у циклі та склеювання рядків через +=.
    public static string Slow(Catalog catalog)
    {
        var report = "";
        foreach (var order in catalog.Orders)
        {
            var product = catalog.Products.First(p => p.Id == order.ProductId);
            report += $"{product.Name};{order.Quantity}\n";
        }

        return report;
    }

    public static string Fast(Catalog catalog)
    {
        var products = catalog.Products.ToDictionary(p => p.Id);
        var report = new StringBuilder();
        foreach (var order in catalog.Orders)
        {
            report.Append(products[order.ProductId].Name).Append(';').Append(order.Quantity).Append('\n');
        }

        return report.ToString();
    }
}
