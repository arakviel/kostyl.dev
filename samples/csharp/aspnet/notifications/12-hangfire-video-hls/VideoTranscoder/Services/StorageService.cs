namespace VideoTranscoder.Services;

public interface IStorageService
{
    Task<string> SaveUploadedFileAsync(IFormFile file, string subfolder, CancellationToken cancellationToken = default);
    string GetAbsolutePath(string relativePath);
}

public class StorageService : IStorageService
{
    private readonly string _webRootPath;

    public StorageService(IWebHostEnvironment env)
    {
        _webRootPath = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        Directory.CreateDirectory(Path.Combine(_webRootPath, "videos", "original"));
        Directory.CreateDirectory(Path.Combine(_webRootPath, "videos", "hls"));
    }

    public async Task<string> SaveUploadedFileAsync(
        IFormFile file,
        string subfolder,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var uniqueName = $"{Guid.NewGuid()}{extension}";

        var directory = Path.Combine(_webRootPath, subfolder.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(directory);

        var absolutePath = Path.Combine(directory, uniqueName);
        var relativePath = $"{subfolder.TrimEnd('/')}/{uniqueName}".Replace(Path.DirectorySeparatorChar, '/');

        await using var stream = new FileStream(absolutePath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return relativePath;
    }

    public string GetAbsolutePath(string relativePath)
        => Path.Combine(_webRootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));
}
