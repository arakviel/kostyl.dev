using System.Text.Json;
using FFMpegCore;
using Hangfire;
using VideoTranscoder.Data;
using VideoTranscoder.Models;

namespace VideoTranscoder.Services;

public interface IVideoAnalysisService
{
    [Queue("video-transcoding")]
    [AutomaticRetry(Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    Task AnalyzeAndDispatchAsync(int videoJobId);
}

public class VideoAnalysisService(
    AppDbContext db,
    IStorageService storage,
    IBackgroundJobClient backgroundJobs,
    ILogger<VideoAnalysisService> logger) : IVideoAnalysisService
{
    private static readonly List<VideoResolution> AllResolutions =
    [
        new() { Name = "360p",  Width = 640,  Height = 360,  VideoBitrateKbps = 800,  AudioBitrateKbps = 96  },
        new() { Name = "480p",  Width = 854,  Height = 480,  VideoBitrateKbps = 1400, AudioBitrateKbps = 128 },
        new() { Name = "720p",  Width = 1280, Height = 720,  VideoBitrateKbps = 2500, AudioBitrateKbps = 128 },
        new() { Name = "1080p", Width = 1920, Height = 1080, VideoBitrateKbps = 5000, AudioBitrateKbps = 192 },
    ];

    public async Task AnalyzeAndDispatchAsync(int videoJobId)
    {
        var job = await db.VideoJobs.FindAsync(videoJobId)
            ?? throw new InvalidOperationException($"VideoJob {videoJobId} не знайдено");

        job.Status = VideoJobStatus.Analyzing;
        await db.SaveChangesAsync();

        try
        {
            var absolutePath = storage.GetAbsolutePath(job.OriginalPath);
            var mediaInfo = await FFProbe.AnalyseAsync(absolutePath);
            var videoStream = mediaInfo.PrimaryVideoStream
                ?? throw new InvalidOperationException("Відеопотік у файлі не знайдено");

            var width = videoStream.Width ?? 0;
            var height = videoStream.Height ?? 0;

            job.SourceWidth = width;
            job.SourceHeight = height;
            job.DurationSeconds = mediaInfo.Duration.TotalSeconds;
            job.SourceCodec = videoStream.CodecName;

            // Обираємо лише якості не вищі за оригінал, без штучного апскейлу
            var selected = AllResolutions
                .Where(r => r.IsApplicableTo(width, height))
                .ToList();

            if (selected.Count == 0)
                selected.Add(AllResolutions[0]);

            job.HlsOutputDirectory = $"videos/hls/{videoJobId}";
            job.SelectedResolutionsJson = JsonSerializer.Serialize(selected);
            job.Status = VideoJobStatus.Transcoding;
            await db.SaveChangesAsync();

            logger.LogInformation(
                "Аналіз {JobId}: {W}x{H}, {Dur:F1}с, кодек {Codec}. Обрано: {Resolutions}",
                videoJobId, videoStream.Width, videoStream.Height,
                mediaInfo.Duration.TotalSeconds, videoStream.CodecName,
                string.Join(", ", selected.Select(r => r.Name)));

            // Ставимо паралельні задачі лише для реально обраних якостей
            string? lastTranscodeJobId = null;
            foreach (var res in selected)
            {
                lastTranscodeJobId = backgroundJobs.Enqueue<IHlsTranscodingService>(
                    x => x.TranscodeToResolutionAsync(videoJobId, res.Name));
            }

            // Фіналізація чекає на найважчу якість (останню в списку)
            backgroundJobs.ContinueJobWith<IHlsTranscodingService>(
                lastTranscodeJobId!,
                x => x.GenerateMasterPlaylistAsync(videoJobId),
                JobContinuationOptions.OnlyOnSucceededState);
        }
        catch (Exception ex)
        {
            job.Status = VideoJobStatus.Failed;
            job.ErrorMessage = ex.Message;
            await db.SaveChangesAsync();
            logger.LogError(ex, "Помилка аналізу відео {JobId}", videoJobId);
            throw;
        }
    }
}
