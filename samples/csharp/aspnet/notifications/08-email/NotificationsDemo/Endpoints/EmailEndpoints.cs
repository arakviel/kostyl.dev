using Microsoft.EntityFrameworkCore;
using MimeKit;
using MimeKit.Utils;
using NotificationsDemo.Email;
using NotificationsDemo.Models;

namespace NotificationsDemo.Endpoints;

public static class EmailEndpoints
{
    public static void MapEmailEndpoints(this WebApplication app)
    {
        app.MapPost("/notifications/email", Create);
        app.MapGet("/emails", async (AppDbContext db) => Results.Ok(await db.Emails
            .OrderBy(e => e.Id)
            .Select(e => new { e.Id, e.To, Status = e.Status.ToString(), e.Attempts, e.SentAt, e.LastError })
            .ToListAsync()));
    }

    private static async Task<IResult> Create(
        SendNotificationRequest request, AppDbContext db, EmailTemplates templates)
    {
        if (!MailboxAddress.TryParse(request.Email, out var address) || !address.Address.Contains('@'))
            return Results.BadRequest(new { message = "Некоректна адреса." });

        var (html, text) = templates.Notification(request.UserName, request.Message, request.ActionUrl);

        db.Notifications.Add(new Notification
        {
            UserId = request.UserId, Type = "email",
            Message = request.Message, ActionUrl = request.ActionUrl
        });
        db.Emails.Add(new OutgoingEmail
        {
            To = address.Address, ToName = request.UserName,
            Subject = "Нове сповіщення", Html = html, Text = text,
            MessageId = MimeUtils.GenerateMessageId("notifications.example")
        });

        // Нотифікація і лист у черзі фіксуються однією транзакцією
        await db.SaveChangesAsync();

        return Results.Accepted("/emails");
    }
}
