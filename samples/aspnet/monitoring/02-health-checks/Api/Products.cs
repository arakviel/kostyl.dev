using Npgsql;
using StackExchange.Redis;

namespace Api;

// Список товарів: спочатку з кешу, а якщо кеш недоступний, з бази.
public sealed class Products(NpgsqlDataSource database, IConnectionMultiplexer redis)
{
    private const string Key = "products";

    public async Task<(string[] Names, string Source)> GetAsync()
    {
        try
        {
            var cached = await redis.GetDatabase().StringGetAsync(Key);
            if (cached.HasValue)
            {
                return (cached.ToString().Split(','), "cache");
            }

            var names = await ReadAsync();
            await redis.GetDatabase().StringSetAsync(Key, string.Join(',', names), TimeSpan.FromMinutes(1));
            return (names, "database");
        }
        catch (Exception exception) when (exception is RedisException or TimeoutException)
        {
            return (await ReadAsync(), "database");
        }
    }

    public async Task SeedAsync()
    {
        await using var command = database.CreateCommand("""
            CREATE TABLE IF NOT EXISTS products (name text PRIMARY KEY);
            INSERT INTO products VALUES ('Клавіатура'), ('Миша'), ('Монітор')
            ON CONFLICT DO NOTHING;
            """);
        await command.ExecuteNonQueryAsync();
    }

    private async Task<string[]> ReadAsync()
    {
        await using var command = database.CreateCommand("SELECT name FROM products ORDER BY name");
        await using var reader = await command.ExecuteReaderAsync();

        var names = new List<string>();
        while (await reader.ReadAsync())
        {
            names.Add(reader.GetString(0));
        }

        return [.. names];
    }
}
