using Microsoft.EntityFrameworkCore;

namespace TaskManager.Infrastructure;

public static class TaskSearch
{
    public static async Task<IReadOnlyList<string>> FindTitlesAsync(AppDbContext db, string query)
    {
        return await db
            .Tasks.Where(task => EF.Functions.ILike(task.Title, $"%{query}%"))
            .Select(task => task.Title)
            .ToListAsync();
    }
}
