using Npgsql;

namespace Shop;

// Демо-дані: 200 клієнтів; клієнти 1–10 постійні, у них десятки й сотні замовлень.
public static class Database
{
    private const string Script = """
        CREATE TABLE IF NOT EXISTS orders (id serial PRIMARY KEY, customer_id int NOT NULL);
        CREATE TABLE IF NOT EXISTS order_items (id serial PRIMARY KEY, order_id int NOT NULL, price numeric NOT NULL);
        CREATE INDEX IF NOT EXISTS orders_customer ON orders (customer_id);

        INSERT INTO orders (customer_id)
        SELECT c
        FROM generate_series(1, 200) AS c,
             LATERAL generate_series(1, CASE WHEN c <= 10 THEN c * 25 ELSE 3 END)
        WHERE NOT EXISTS (SELECT 1 FROM orders);

        INSERT INTO order_items (order_id, price)
        SELECT o.id, 100 + (o.id * n) % 900
        FROM orders AS o, generate_series(1, 135) AS n
        WHERE NOT EXISTS (SELECT 1 FROM order_items);

        ANALYZE;
        """;

    public static async Task SeedAsync(NpgsqlDataSource database)
    {
        await using var command = database.CreateCommand(Script);
        await command.ExecuteNonQueryAsync();
    }
}
