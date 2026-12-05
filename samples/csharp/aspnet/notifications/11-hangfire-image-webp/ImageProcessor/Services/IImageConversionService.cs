using Hangfire;

namespace ImageProcessor.Services;

public interface IImageConversionService
{
    [Queue("image-processing")]
    [AutomaticRetry(Attempts = 2, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    Task ConvertToWebPAsync(int jobId, CancellationToken cancellationToken);

    bool IsFormatSupported(string fileExtension);
}
