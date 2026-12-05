using Hangfire;

namespace VideoTranscoder.Services;

public class VideoProcessingOrchestrator(IBackgroundJobClient jobs)
{
    public string StartProcessingPipeline(int videoJobId)
        => jobs.Enqueue<IVideoAnalysisService>(x => x.AnalyzeAndDispatchAsync(videoJobId));
}
