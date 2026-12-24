using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Endpoints;
using TaskManager.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// під час build генератор специфікації запускає Program.cs, і бази в нього немає
if (
    !string.Equals(
        System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name,
        "GetDocument.Insider",
        StringComparison.Ordinal
    )
)
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.MapTaskEndpoints();
app.MapProjectEndpoints();
app.MapDigestEndpoints();

await app.RunAsync();
