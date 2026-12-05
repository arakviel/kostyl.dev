namespace VideoTranscoder.Models;

public enum VideoJobStatus
{
    Uploading,
    Analyzing,
    Transcoding,
    Finalizing,
    Completed,
    Failed
}

public class VideoResolution
{
    public string Name { get; init; } = string.Empty;
    public int Width { get; init; }
    public int Height { get; init; }
    public int VideoBitrateKbps { get; init; }
    public int AudioBitrateKbps { get; init; }

    public bool IsApplicableTo(int sourceWidth, int sourceHeight)
        => sourceWidth >= Width && sourceHeight >= Height;
}

public class VideoJob
{
    public int Id { get; set; }
    public string OriginalPath { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public long OriginalSizeBytes { get; set; }

    public int? SourceWidth { get; set; }
    public int? SourceHeight { get; set; }
    public double? DurationSeconds { get; set; }
    public string? SourceCodec { get; set; }

    public string? HlsOutputDirectory { get; set; }
    public string? MasterPlaylistUrl { get; set; }
    public string? SelectedResolutionsJson { get; set; }

    public VideoJobStatus Status { get; set; } = VideoJobStatus.Uploading;
    public string? HangfireAnalysisJobId { get; set; }
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}
