namespace Shop;

public sealed record Order(int UserId, string Payment, double Total);
