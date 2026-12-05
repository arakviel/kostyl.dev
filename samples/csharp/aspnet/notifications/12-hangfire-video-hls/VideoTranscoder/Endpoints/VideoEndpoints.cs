using System.Net;
using VideoTranscoder.Data;
using VideoTranscoder.Models;
using VideoTranscoder.Services;

namespace VideoTranscoder.Endpoints;

public static class VideoEndpoints
{
    private static readonly HashSet<string> AllowedExtensions = [".mp4", ".avi", ".mov", ".mkv", ".webm"];

    public static void MapVideoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/videos").WithTags("Videos");

        group.MapPost("/upload", UploadVideoAsync).DisableAntiforgery();
        group.MapGet("/{jobId:int}/status", GetJobStatusAsync);
        group.MapGet("/{jobId:int}/player", GetPlayerPageAsync);
    }

    private static async Task<IResult> UploadVideoAsync(
        IFormFile file,
        AppDbContext db,
        IStorageService storage,
        VideoProcessingOrchestrator orchestrator,
        CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return Results.BadRequest(new
            {
                error = $"Непідтримуваний формат '{extension}'. Дозволені: .mp4, .avi, .mov, .mkv, .webm"
            });
        }

        const long maxSizeBytes = 2L * 1024 * 1024 * 1024;
        if (file.Length == 0 || file.Length > maxSizeBytes)
            return Results.BadRequest(new { error = "Розмір файлу має бути від 1 байта до 2 ГБ." });

        var originalPath = await storage.SaveUploadedFileAsync(file, "videos/original", cancellationToken);

        var job = new VideoJob
        {
            OriginalPath = originalPath,
            OriginalFileName = file.FileName,
            OriginalSizeBytes = file.Length,
            Status = VideoJobStatus.Analyzing
        };
        db.VideoJobs.Add(job);
        await db.SaveChangesAsync(cancellationToken);

        var hangfireJobId = orchestrator.StartProcessingPipeline(job.Id);
        job.HangfireAnalysisJobId = hangfireJobId;
        await db.SaveChangesAsync(cancellationToken);

        return Results.Accepted($"/videos/{job.Id}/status", new
        {
            jobId = job.Id,
            hangfireJobId,
            statusUrl = $"/videos/{job.Id}/status",
            originalFileName = file.FileName,
            originalSizeMb = Math.Round(file.Length / 1024.0 / 1024.0, 2)
        });
    }

    private static async Task<IResult> GetJobStatusAsync(int jobId, AppDbContext db)
    {
        var job = await db.VideoJobs.FindAsync(jobId);
        if (job is null)
            return Results.NotFound(new { error = $"Відеозадачу {jobId} не знайдено." });

        return Results.Ok(new
        {
            jobId = job.Id,
            status = job.Status.ToString(),
            originalFileName = job.OriginalFileName,
            sourceResolution = job.SourceWidth.HasValue ? $"{job.SourceWidth}x{job.SourceHeight}" : null,
            durationSeconds = job.DurationSeconds,
            masterPlaylistUrl = job.MasterPlaylistUrl,
            playerUrl = job.Status == VideoJobStatus.Completed ? $"/videos/{job.Id}/player" : null,
            errorMessage = job.ErrorMessage,
            createdAt = job.CreatedAt,
            completedAt = job.CompletedAt
        });
    }

    private static async Task<IResult> GetPlayerPageAsync(int jobId, AppDbContext db)
    {
        var job = await db.VideoJobs.FindAsync(jobId);
        if (job is null) return Results.NotFound();
        if (job.Status != VideoJobStatus.Completed)
            return Results.BadRequest(new { error = "Відео ще не готове до відтворення." });

        var safeTitle = WebUtility.HtmlEncode(job.OriginalFileName);
        var html = $$"""
            <!DOCTYPE html>
            <html lang="uk">
            <head>
                <meta charset="UTF-8">
                <title>{{safeTitle}}</title>
                <script src="https://cdn.jsdelivr.net/npm/hls.js@1"></script>
                <style>
                    body { margin: 0; background: #0f172a; display: flex; justify-content: center; align-items: center; min-height: 100vh; }
                    video { max-width: 90vw; max-height: 85vh; border-radius: 8px; }
                </style>
            </head>
            <body>
                <video id="video" controls></video>
                <script>
                    const video = document.getElementById('video');
                    const src = '{{job.MasterPlaylistUrl}}';
                    if (Hls.isSupported()) {
                        const hls = new Hls({ startLevel: -1, maxBufferLength: 30 });
                        hls.loadSource(src);
                        hls.attachMedia(video);
                    } else if (video.canPlayType('application/vnd.apple.mpegurl')) {
                        video.src = src;
                    }
                </script>
            </body>
            </html>
            """;

        return Results.Content(html, "text/html; charset=utf-8");
    }
}
