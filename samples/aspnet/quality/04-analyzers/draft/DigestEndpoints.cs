using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;
using TaskManager.Infrastructure;

namespace TaskManager.Api.Endpoints;

public static class DigestEndpoints
{
    public static void MapDigestEndpoints(this WebApplication app)
    {
        app.MapGet("/digest", (AppDbContext db) =>
        {
            var tasks = db.Tasks.Where(t => t.IsDone == false).ToListAsync().Result;
            var today = DateTime.Now.Date;

            var lines = new List<string>();
            foreach (var task in tasks)
            {
                if (task.Priority == Priority.High)
                {
                    if (task.CreatedAt < today)
                    {
                        lines.Add("! " + task.Title);
                    }
                }
            }

            Console.WriteLine("digest built: " + lines.Count.ToString());

            var text = "";
            foreach (var line in lines)
                text += line + "\n";

            if (lines.Where(l => l.ToLower().Contains("release")).Count() > 0)
            {
                text = "RELEASE\n" + text;
            }

            return Results.Text(text);
        });
    }
}
