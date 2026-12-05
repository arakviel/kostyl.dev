using System.Diagnostics;
using System.Text;
using System.Text.Json;
using FFMpegCore;
using FFMpegCore.Enums;
using Hangfire;
using VideoTranscoder.Data;
using VideoTranscoder.Models;

namespace VideoTranscoder.Services;

public interface IHlsTranscodingService
{
    [Queue("video-transcoding")]
    [AutomaticRetry(Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    Task TranscodeToResolutionAsync(int videoJobId, string resolutionName);

    [Queue("video-transcoding")]
    [AutomaticRetry(Attempts = 10, DelaysInSeconds = [2, 3, 5, 10, 15], OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    Task GenerateMasterPlaylistAsync(int videoJobId);
}

public class HlsTranscodingService(
    AppDbContext db,
    IStorageService storage,
    ILogger<HlsTranscodingService> logger) : IHlsTranscodingService
{
    private const int SegmentDurationSeconds = 4;

    public async Task TranscodeToResolutionAsync(int videoJobId, string resolutionName)
    {
        var job = await db.VideoJobs.FindAsync(videoJobId)
            ?? throw new InvalidOperationException($"VideoJob {videoJobId} не знайдено");

        var resolutions = JsonSerializer.Deserialize<List<VideoResolution>>(
            job.SelectedResolutionsJson ?? "[]")!;
        var resolution = resolutions.FirstOrDefault(r => r.Name == resolutionName)
            ?? throw new InvalidOperationException($"Якість '{resolutionName}' не знайдено в задачі {videoJobId}");

        var absoluteResDir = storage.GetAbsolutePath($"{job.HlsOutputDirectory}/{resolutionName}");
        Directory.CreateDirectory(absoluteResDir);

        var inputPath = storage.GetAbsolutePath(job.OriginalPath);
        var segmentPattern = Path.Combine(absoluteResDir, $"{resolutionName}_%03d.ts");
        var playlistPath = Path.Combine(absoluteResDir, $"playlist_{resolutionName}.m3u8");

        var sw = Stopwatch.StartNew();
        var lastLoggedStep = -1;

        await FFMpegArguments
            .FromFileInput(inputPath)
            .OutputToFile(playlistPath, overwrite: true, opts => opts
                .WithVideoCodec(VideoCodec.LibX264)
                .WithConstantRateFactor(23)
                .WithVideoBitrate(resolution.VideoBitrateKbps)
                .WithVideoFilters(f => f.Scale(resolution.Width, resolution.Height))
                .WithAudioCodec(AudioCodec.Aac)
                .WithAudioBitrate(resolution.AudioBitrateKbps)
                .ForceFormat("hls")
                .WithCustomArgument($"-hls_time {SegmentDurationSeconds}")
                .WithCustomArgument("-hls_playlist_type vod")
                .WithCustomArgument($"-hls_segment_filename \"{segmentPattern}\""))
            .NotifyOnPercentageProgress(percent =>
            {
                var step = (int)percent / 25 * 25;
                if (step > lastLoggedStep)
                {
                    lastLoggedStep = step;
                    logger.LogInformation("Транскодування {JobId} ({Resolution}): {Percent}%",
                        videoJobId, resolutionName, (int)percent);
                }
            }, job.DurationSeconds.HasValue ? TimeSpan.FromSeconds(job.DurationSeconds.Value) : TimeSpan.Zero)
            .ProcessAsynchronously();

        sw.Stop();
        var speedRatio = job.DurationSeconds.HasValue && sw.Elapsed.TotalSeconds > 0
            ? job.DurationSeconds.Value / sw.Elapsed.TotalSeconds
            : 0;

        logger.LogInformation(
            "Завершено {JobId} {Resolution} ({W}x{H}) за {Elapsed:F2} с (швидкість {Ratio:F1}x)",
            videoJobId, resolutionName, resolution.Width, resolution.Height, sw.Elapsed.TotalSeconds, speedRatio);
    }

    public async Task GenerateMasterPlaylistAsync(int videoJobId)
    {
        var job = await db.VideoJobs.FindAsync(videoJobId)
            ?? throw new InvalidOperationException($"VideoJob {videoJobId} не знайдено");

        var resolutions = JsonSerializer.Deserialize<List<VideoResolution>>(
            job.SelectedResolutionsJson ?? "[]")!;

        // Бар'єр готовності: переконуємося, що всі паралельні якості вже завершили запис .m3u8
        foreach (var res in resolutions)
        {
            var variantPath = storage.GetAbsolutePath(
                $"{job.HlsOutputDirectory}/{res.Name}/playlist_{res.Name}.m3u8");

            if (!File.Exists(variantPath))
                throw new InvalidOperationException($"Варіант {res.Name} ще не готовий, повторимо пізніше.");
        }

        job.Status = VideoJobStatus.Finalizing;
        await db.SaveChangesAsync();

        var masterContent = BuildMasterPlaylist(resolutions);
        var masterPath = storage.GetAbsolutePath($"{job.HlsOutputDirectory}/master.m3u8");
        await File.WriteAllTextAsync(masterPath, masterContent);

        job.MasterPlaylistUrl = $"/{job.HlsOutputDirectory}/master.m3u8";
        job.Status = VideoJobStatus.Completed;
        job.CompletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        logger.LogInformation("Створено master.m3u8 для задачі {JobId}: {Url}",
            videoJobId, job.MasterPlaylistUrl);
    }

    private static string BuildMasterPlaylist(List<VideoResolution> resolutions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("#EXTM3U");
        sb.AppendLine("#EXT-X-VERSION:3");
        sb.AppendLine();

        foreach (var res in resolutions.OrderBy(r => r.VideoBitrateKbps))
        {
            var bandwidthBps = (res.VideoBitrateKbps + res.AudioBitrateKbps) * 1000;
            sb.AppendLine($"#EXT-X-STREAM-INF:BANDWIDTH={bandwidthBps},RESOLUTION={res.Width}x{res.Height},CODECS=\"avc1.42E01E,mp4a.40.2\",NAME=\"{res.Name}\"");
            sb.AppendLine($"{res.Name}/playlist_{res.Name}.m3u8");
            sb.AppendLine();
        }

        return sb.ToString();
    }
}
