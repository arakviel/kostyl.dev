using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace TaskManager.Infrastructure;

public static class TaskSearch
{
    public static async Task<IReadOnlyList<string>> FindTitlesAsync(AppDbContext db, string query)
    {
        var connection = (NpgsqlConnection)db.Database.GetDbConnection();
        await connection.OpenAsync();

        var command = new NpgsqlCommand(
            "SELECT \"Title\" FROM \"Tasks\" WHERE \"Title\" ILIKE '%" + query + "%'",
            connection
        );
        var reader = await command.ExecuteReaderAsync();

        var titles = new List<string>();
        while (await reader.ReadAsync())
        {
            titles.Add(reader.GetString(0));
        }

        return titles;
    }
}
