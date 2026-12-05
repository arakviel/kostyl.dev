using ImageProcessor.Data;
using ImageProcessor.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace ImageProcessor.Services;

public class ImageConversionService(
    AppDbContext db,
    IStorageService storage,
    ILogger<ImageConversionService> logger) : IImageConversionService
{
    private static readonly HashSet<string> SupportedFormats =
        [".jpg", ".jpeg", ".png", ".bmp", ".tiff", ".tif", ".gif", ".webp"];

    public async Task ConvertToWebPAsync(int jobId, CancellationToken cancellationToken)
    {
        var job = await db.ConversionJobs.FindAsync([jobId], cancellationToken)
            ?? throw new InvalidOperationException($"ConversionJob {jobId} не знайдено");

        job.Status = ConversionStatus.Processing;
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Початок WebP-конвертації для задачі {JobId}, файл: {File}",
            jobId, job.OriginalFileName);

        try
        {
            var absoluteOriginalPath = storage.GetAbsolutePath(job.OriginalPath);
            if (!File.Exists(absoluteOriginalPath))
                throw new FileNotFoundException($"Оригінальний файл не знайдено: {absoluteOriginalPath}");

            using var image = await Image.LoadAsync(absoluteOriginalPath, cancellationToken);
            ResizeIfNeeded(image);

            var encoder = new WebpEncoder
            {
                Quality = job.TargetQuality,
                Method = WebpEncodingMethod.BestQuality
            };

            await using var memoryStream = new MemoryStream();
            await image.SaveAsWebpAsync(memoryStream, encoder, cancellationToken);
            var webpBytes = memoryStream.ToArray();

            var baseName = Path.GetFileNameWithoutExtension(job.OriginalPath.Split('/').Last());
            var webpRelativePath = await storage.SaveBytesAsync(
                webpBytes, $"{baseName}.webp", "webp", cancellationToken);

            job.WebpPath = webpRelativePath;
            job.WebpSizeBytes = webpBytes.Length;
            job.Status = ConversionStatus.Completed;
            job.ProcessedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);

            var compressionRatio = (1.0 - (double)webpBytes.Length / job.OriginalSizeBytes) * 100;
            logger.LogInformation(
                "WebP-конвертацію завершено ({JobId}): {OrigSize:N0} Б -> {WebpSize:N0} Б (стиснення {Ratio:F1}%)",
                jobId, job.OriginalSizeBytes, webpBytes.Length, compressionRatio);
        }
        catch (UnknownImageFormatException ex)
        {
            // Пошкоджений або підроблений файл немає сенсу повторювати
            job.Status = ConversionStatus.Failed;
            job.ErrorMessage = "Непідтримуваний або пошкоджений формат зображення";
            job.ProcessedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(CancellationToken.None);

            logger.LogWarning(ex, "Пошкоджений файл у задачі {JobId}, повтори скасовано", jobId);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            job.Status = ConversionStatus.Failed;
            job.ErrorMessage = ex.Message;
            job.ProcessedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(CancellationToken.None);

            logger.LogError(ex, "Помилка WebP-конвертації для задачі {JobId}", jobId);
            throw;
        }
    }

    public bool IsFormatSupported(string fileExtension)
        => SupportedFormats.Contains(fileExtension.ToLowerInvariant());

    private static void ResizeIfNeeded(Image image, int maxWidth = 4096, int maxHeight = 4096)
    {
        if (image.Width > maxWidth || image.Height > maxHeight)
        {
            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(maxWidth, maxHeight),
                Mode = ResizeMode.Max,
                Sampler = KnownResamplers.Lanczos3
            }));
        }
    }
}
