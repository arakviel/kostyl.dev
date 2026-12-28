using Microsoft.EntityFrameworkCore;

namespace Shop;

public record OrderRequest(int CustomerId, decimal Total, string CardNumber, string[] Items);

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "new";
}

public class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
}
