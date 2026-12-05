namespace TelegramNotifier.Models;

public enum CampaignStatus
{
    Draft, Starting, InProgress, Completed, Failed
}

public class NotificationCampaign
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string MessageText { get; set; } = string.Empty;

    public int TotalRecipients { get; set; }
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
    public int BlockedCount { get; set; }

    public CampaignStatus Status { get; set; } = CampaignStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public ICollection<CampaignBatch> Batches { get; set; } = [];
}

public class CampaignBatch
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    public int BatchNumber { get; set; }
    public int RecipientCount { get; set; }
    public string ChatIdsJson { get; set; } = "[]";
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
    public int BlockedCount { get; set; }
    public string? HangfireJobId { get; set; }
    public DateTime? CompletedAt { get; set; }

    public NotificationCampaign Campaign { get; set; } = null!;
}
