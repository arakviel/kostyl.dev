namespace ImageProcessor.Services;

public interface IStorageService
{
    Task<string> SaveUploadedFileAsync(IFormFile file, string subfolder, CancellationToken cancellationToken = default);
    Task<string> SaveBytesAsync(byte[] data, string fileName, string subfolder, CancellationToken cancellationToken = default);
    string GetAbsolutePath(string relativePath);
}

public class StorageService : IStorageService
{
    private readonly string _webRootPath;
    private readonly string _imagesRoot;
    private readonly ILogger<StorageService> _logger;

    public StorageService(IWebHostEnvironment env, ILogger<StorageService> logger)
    {
        _logger = logger;
        _webRootPath = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        _imagesRoot = Path.Combine(_webRootPath, "images");

        Directory.CreateDirectory(Path.Combine(_imagesRoot, "original"));
        Directory.CreateDirectory(Path.Combine(_imagesRoot, "webp"));
    }

    public async Task<string> SaveUploadedFileAsync(
        IFormFile file,
        string subfolder,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var uniqueName = $"{Guid.NewGuid()}{extension}";

        var directory = Path.Combine(_imagesRoot, subfolder);
        Directory.CreateDirectory(directory);

        var absolutePath = Path.Combine(directory, uniqueName);
        var relativePath = Path.Combine("images", subfolder, uniqueName)
            .Replace(Path.DirectorySeparatorChar, '/');

        await using var stream = new FileStream(absolutePath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        _logger.LogInformation("Збережено оригінал: {RelativePath}", relativePath);
        return relativePath;
    }

    public async Task<string> SaveBytesAsync(
        byte[] data,
        string fileName,
        string subfolder,
        CancellationToken cancellationToken = default)
    {
        var directory = Path.Combine(_imagesRoot, subfolder);
        Directory.CreateDirectory(directory);

        var absolutePath = Path.Combine(directory, fileName);
        var relativePath = Path.Combine("images", subfolder, fileName)
            .Replace(Path.DirectorySeparatorChar, '/');

        await File.WriteAllBytesAsync(absolutePath, data, cancellationToken);
        return relativePath;
    }

    public string GetAbsolutePath(string relativePath)
        => Path.Combine(_webRootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));
}
