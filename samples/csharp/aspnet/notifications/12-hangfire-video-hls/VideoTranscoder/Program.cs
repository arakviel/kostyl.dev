using FFMpegCore;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using VideoTranscoder.Data;
using VideoTranscoder.Endpoints;
using VideoTranscoder.Infrastructure;
using VideoTranscoder.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не задано рядок підключення DefaultConnection.");

builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseNpgsql(connectionString));

// Якщо шлях до FFmpeg не задано явно в конфігурації, FFMpegCore шукає його у PATH
if (builder.Configuration["FFmpeg:BinaryFolder"] is { Length: > 0 } ffmpegFolder)
{
    GlobalFFOptions.Configure(opts => opts.BinaryFolder = ffmpegFolder);
}

builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(opts => opts.UseNpgsqlConnection(connectionString)));

builder.Services.AddHangfireServer(opts =>
{
    opts.WorkerCount = Math.Max(1, Environment.ProcessorCount - 1);
    opts.Queues = ["video-transcoding", "default"];
    opts.ServerName = "video-transcoder";
});

builder.Services.AddScoped<IVideoAnalysisService, VideoAnalysisService>();
builder.Services.AddScoped<IHlsTranscodingService, HlsTranscodingService>();
builder.Services.AddScoped<IStorageService, StorageService>();
builder.Services.AddScoped<VideoProcessingOrchestrator>();

builder.Services.Configure<FormOptions>(opts =>
{
    opts.MultipartBodyLengthLimit = 2L * 1024 * 1024 * 1024; // 2 ГБ
});

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

// Обов'язково реєструємо MIME-типи HLS, інакше StaticFiles поверне 404 на .m3u8 та .ts
var contentTypeProvider = new FileExtensionContentTypeProvider();
contentTypeProvider.Mappings[".m3u8"] = "application/vnd.apple.mpegurl";
contentTypeProvider.Mappings[".ts"] = "video/mp2t";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = contentTypeProvider });

app.MapOpenApi();
app.MapScalarApiReference();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = app.Environment.IsDevelopment() ? [] : [new RoleBasedDashboardAuthFilter()]
});

app.MapVideoEndpoints();

app.Run();
