using Hangfire;
using Hangfire.Storage;
using ImageProcessor.Data;
using ImageProcessor.Models;
using ImageProcessor.Services;
using Microsoft.EntityFrameworkCore;

namespace ImageProcessor.Endpoints;

public static class ImageEndpoints
{
    public static void MapImageEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/images").WithTags("Images");

        group.MapPost("/upload", UploadImageAsync).DisableAntiforgery();
        group.MapGet("/{jobId:int}/status", GetJobStatusAsync);
        group.MapGet("/", GetAllJobsAsync);
    }

    private static async Task<IResult> UploadImageAsync(
        IFormFile file,
        AppDbContext db,
        IStorageService storage,
        IImageConversionService conversionService,
        IBackgroundJobClient backgroundJobs,
        int quality = 85,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(file.FileName);
        if (!conversionService.IsFormatSupported(extension))
        {
            return Results.BadRequest(new
            {
                error = $"Непідтримуваний формат '{extension}'. Дозволені: .jpg, .jpeg, .png, .bmp, .tiff, .gif, .webp"
            });
        }

        const long maxSizeBytes = 50 * 1024 * 1024;
        if (file.Length == 0 || file.Length > maxSizeBytes)
        {
            return Results.BadRequest(new
            {
                error = "Розмір файлу має бути від 1 байта до 50 МБ."
            });
        }

        var originalPath = await storage.SaveUploadedFileAsync(file, "original", cancellationToken);

        var job = new ConversionJob
        {
            OriginalPath = originalPath,
            OriginalFileName = file.FileName,
            OriginalSizeBytes = file.Length,
            TargetQuality = Math.Clamp(quality, 1, 100),
            Status = ConversionStatus.Pending
        };
        db.ConversionJobs.Add(job);
        await db.SaveChangesAsync(cancellationToken);

        var hangfireJobId = backgroundJobs.Enqueue<IImageConversionService>(
            x => x.ConvertToWebPAsync(job.Id, CancellationToken.None));

        job.HangfireJobId = hangfireJobId;
        await db.SaveChangesAsync(cancellationToken);

        return Results.Accepted($"/images/{job.Id}/status", new
        {
            jobId = job.Id,
            hangfireJobId,
            statusUrl = $"/images/{job.Id}/status",
            originalFileName = file.FileName,
            originalSizeKb = Math.Round(file.Length / 1024.0, 1)
        });
    }

    private static async Task<IResult> GetJobStatusAsync(
        int jobId,
        AppDbContext db,
        IMonitoringApi monitoringApi)
    {
        var job = await db.ConversionJobs.FindAsync(jobId);
        if (job is null)
            return Results.NotFound(new { error = $"Задачу {jobId} не знайдено." });

        var hangfireState = job.HangfireJobId is not null
            ? monitoringApi.JobDetails(job.HangfireJobId)?.History.FirstOrDefault()?.StateName
            : null;

        object response = job.Status switch
        {
            ConversionStatus.Pending => new
            {
                jobId = job.Id,
                status = "Pending",
                hangfireState,
                originalFileName = job.OriginalFileName,
                queuedAt = job.CreatedAt
            },
            ConversionStatus.Processing => new
            {
                jobId = job.Id,
                status = "Processing",
                hangfireState,
                originalFileName = job.OriginalFileName,
                queuedAt = job.CreatedAt
            },
            ConversionStatus.Completed => new
            {
                jobId = job.Id,
                status = "Completed",
                hangfireState,
                originalFileName = job.OriginalFileName,
                originalSizeBytes = job.OriginalSizeBytes,
                webpSizeBytes = job.WebpSizeBytes,
                compressionPercent = job.WebpSizeBytes.HasValue
                    ? Math.Round((1.0 - (double)job.WebpSizeBytes.Value / job.OriginalSizeBytes) * 100, 1)
                    : 0,
                webpUrl = $"/{job.WebpPath}",
                processedAt = job.ProcessedAt,
                durationMs = job.ProcessedAt.HasValue
                    ? (int)(job.ProcessedAt.Value - job.CreatedAt).TotalMilliseconds
                    : 0
            },
            ConversionStatus.Failed => new
            {
                jobId = job.Id,
                status = "Failed",
                hangfireState,
                error = job.ErrorMessage,
                originalFileName = job.OriginalFileName,
                failedAt = job.ProcessedAt
            },
            _ => new { jobId = job.Id, status = job.Status.ToString(), hangfireState }
        };

        return Results.Ok(response);
    }

    private static async Task<IResult> GetAllJobsAsync(
        AppDbContext db,
        ConversionStatus? status = null,
        int page = 1,
        int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.ConversionJobs.AsNoTracking().AsQueryable();
        if (status.HasValue)
            query = query.Where(j => j.Status == status.Value);

        var total = await query.CountAsync();
        var jobs = await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(j => new
            {
                j.Id,
                j.OriginalFileName,
                Status = j.Status.ToString(),
                j.OriginalSizeBytes,
                j.WebpSizeBytes,
                j.CreatedAt,
                j.ProcessedAt,
                WebpUrl = j.WebpPath != null ? $"/{j.WebpPath}" : null
            })
            .ToListAsync();

        return Results.Ok(new { total, page, pageSize, jobs });
    }
}
