using Hangfire;
using Microsoft.EntityFrameworkCore;
using TelegramNotifier.Data;
using TelegramNotifier.Models;
using TelegramNotifier.Services;

namespace TelegramNotifier.Endpoints;

public record CreateCampaignRequest(string Title, string MessageText);

public static class CampaignEndpoints
{
    public static void MapCampaignEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/campaigns", async (CreateCampaignRequest request, AppDbContext db) =>
        {
            var campaign = new NotificationCampaign
            {
                Title = request.Title,
                MessageText = request.MessageText
            };
            db.NotificationCampaigns.Add(campaign);
            await db.SaveChangesAsync();
            return Results.Created($"/campaigns/{campaign.Id}/status", new { campaign.Id, campaign.Title });
        });

        app.MapPost("/campaigns/{id:int}/send", async (
            int id,
            AppDbContext db,
            IBackgroundJobClient jobs) =>
        {
            var campaign = await db.NotificationCampaigns.FindAsync(id);
            if (campaign is null) return Results.NotFound();
            if (campaign.Status != CampaignStatus.Draft)
                return Results.Conflict(new { error = "Кампанія вже запущена або завершена." });

            var jobId = jobs.Enqueue<CampaignOrchestrator>(
                "campaigns",
                x => x.StartCampaignAsync(id));

            campaign.Status = CampaignStatus.Starting;
            await db.SaveChangesAsync();

            return Results.Accepted($"/campaigns/{id}/status", new { campaignId = id, hangfireJobId = jobId });
        });

        app.MapGet("/campaigns/{id:int}/status", async (int id, AppDbContext db) =>
        {
            var campaign = await db.NotificationCampaigns
                .Include(c => c.Batches)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (campaign is null) return Results.NotFound();

            var completedBatches = campaign.Batches.Count(b => b.CompletedAt.HasValue);
            return Results.Ok(new
            {
                campaign.Id,
                campaign.Title,
                status = campaign.Status.ToString(),
                progress = new
                {
                    total = campaign.TotalRecipients,
                    sent = campaign.SentCount,
                    blocked = campaign.BlockedCount,
                    failed = campaign.FailedCount
                },
                batches = new { completed = completedBatches, total = campaign.Batches.Count },
                campaign.StartedAt,
                campaign.CompletedAt
            });
        });
    }
}
