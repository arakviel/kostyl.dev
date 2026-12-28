using Npgsql;

namespace Shop;

// Знижка залежить від суми всіх попередніх замовлень клієнта.
public sealed class LoyaltyService(NpgsqlDataSource database)
{
    public async Task<decimal> GetDiscountAsync(int customerId, CancellationToken token)
    {
        var orderIds = await GetOrderIdsAsync(customerId, token);

        var spent = 0m;
        foreach (var orderId in orderIds)
        {
            spent += await GetOrderTotalAsync(orderId, token);
        }

        return spent > 50_000m ? 0.10m : 0m;
    }

    private async Task<List<int>> GetOrderIdsAsync(int customerId, CancellationToken token)
    {
        await using var command = database.CreateCommand(
            "SELECT id FROM orders WHERE customer_id = $1");
        command.Parameters.AddWithValue(customerId);

        var ids = new List<int>();
        await using var reader = await command.ExecuteReaderAsync(token);
        while (await reader.ReadAsync(token))
        {
            ids.Add(reader.GetInt32(0));
        }

        return ids;
    }

    private async Task<decimal> GetOrderTotalAsync(int orderId, CancellationToken token)
    {
        await using var command = database.CreateCommand(
            "SELECT coalesce(sum(price), 0) FROM order_items WHERE order_id = $1");
        command.Parameters.AddWithValue(orderId);

        return (decimal)(await command.ExecuteScalarAsync(token))!;
    }
}
