using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Models;
using NotificationsDemo.Services;

namespace NotificationsDemo.Endpoints;

public static class PushEndpoints
{
    public static void MapPushEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/push");

        group.MapGet("/public-key", (IConfiguration configuration) =>
            Results.Ok(new { publicKey = configuration["Vapid:PublicKey"] }));
        group.MapGet("/subscriptions", GetSubscriptions);
        group.MapPost("/subscriptions", Subscribe);
        group.MapDelete("/subscriptions", Unsubscribe);
    }

    private static async Task<IResult> Subscribe(
        SubscribeRequest request, AppDbContext db, PushEndpointPolicy policy)
    {
        if (!policy.IsAllowed(request.Endpoint))
            return Results.BadRequest(new { message = "Невідомий push service." });

        var existing = await db.PushSubscriptions
            .FirstOrDefaultAsync(s => s.Endpoint == request.Endpoint);

        // Повторна підписка оновлює власника і ключі
        var subscription = existing ?? new PushSubscriptionEntity { Endpoint = request.Endpoint };
        subscription.UserId = request.UserId;
        subscription.P256DH = request.P256DH;
        subscription.Auth = request.Auth;

        if (existing is null)
            db.PushSubscriptions.Add(subscription);

        await db.SaveChangesAsync();

        return existing is null ? Results.Created("/push/subscriptions", null) : Results.Ok();
    }

    private static async Task<IResult> Unsubscribe([Microsoft.AspNetCore.Mvc.FromBody] UnsubscribeRequest request, AppDbContext db)
    {
        await db.PushSubscriptions.Where(s => s.Endpoint == request.Endpoint).ExecuteDeleteAsync();
        return Results.NoContent();
    }

    // Лише для навчального стенда: ключі підписки назовні не віддають
    private static async Task<IResult> GetSubscriptions(int userId, AppDbContext db) =>
        Results.Ok(await db.PushSubscriptions
            .Where(s => s.UserId == userId)
            .Select(s => new { s.Id, host = s.Endpoint.Substring(0, 40), s.CreatedAt })
            .ToListAsync());
}
