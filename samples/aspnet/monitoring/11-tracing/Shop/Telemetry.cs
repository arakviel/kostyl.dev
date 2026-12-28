using System.Diagnostics;

namespace Shop;

/// <summary>Джерело власних spans магазину. Його ім'я передається в AddSource.</summary>
public static class Telemetry
{
    public const string SourceName = "Shop.Orders";

    public static readonly ActivitySource Source = new(SourceName);
}
