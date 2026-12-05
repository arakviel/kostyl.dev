using Hangfire;
using Hangfire.PostgreSql;
using ImageProcessor.Data;
using ImageProcessor.Endpoints;
using ImageProcessor.Infrastructure;
using ImageProcessor.Services;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не задано рядок підключення DefaultConnection.");

builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseNpgsql(connectionString));

builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(opts => opts.UseNpgsqlConnection(connectionString)));

// Обмежуємо кількість воркерів, бо обробка зображень навантажує CPU і пам'ять
builder.Services.AddHangfireServer(opts =>
{
    opts.WorkerCount = Math.Max(1, Environment.ProcessorCount - 1);
    opts.Queues = ["image-processing", "default"];
    opts.ServerName = "image-processor-server";
});

builder.Services.AddSingleton(_ => JobStorage.Current.GetMonitoringApi());
builder.Services.AddScoped<IImageConversionService, ImageConversionService>();
builder.Services.AddScoped<IStorageService, StorageService>();

builder.Services.Configure<FormOptions>(opts =>
{
    opts.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50 МБ
});

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseStaticFiles();
app.MapOpenApi();
app.MapScalarApiReference();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = app.Environment.IsDevelopment() ? [] : [new RoleBasedDashboardAuthFilter()]
});

app.MapImageEndpoints();

app.Run();
