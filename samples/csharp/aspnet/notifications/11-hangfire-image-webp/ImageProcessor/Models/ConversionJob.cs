namespace ImageProcessor.Models;

public enum ConversionStatus
{
    Pending,
    Processing,
    Completed,
    Failed
}

public class ConversionJob
{
    public int Id { get; set; }
    public string OriginalPath { get; set; } = string.Empty;
    public string? WebpPath { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public long OriginalSizeBytes { get; set; }
    public long? WebpSizeBytes { get; set; }
    public int TargetQuality { get; set; } = 85;
    public ConversionStatus Status { get; set; } = ConversionStatus.Pending;
    public string? HangfireJobId { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
}
