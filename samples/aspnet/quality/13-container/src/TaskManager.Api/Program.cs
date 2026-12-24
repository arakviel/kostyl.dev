using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Endpoints;
using TaskManager.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// помилки 4xx і 5xx мають один формат: application/problem+json
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    // число лише як число: інакше в специфікації тип "integer або string"
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    // без цих двох API приймає запит без обов'язкового поля та падає з 500
    options.SerializerOptions.RespectNullableAnnotations = true;
    options.SerializerOptions.RespectRequiredConstructorParameters = true;
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
);

var app = builder.Build();

// додає тіло problem+json до відповідей, у яких його немає
app.UseStatusCodePages();

// зібраний фронтенд лежить у wwwroot: у контейнері його віддає API
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// під час build генератор специфікації запускає Program.cs, і бази в нього немає
if (
    !string.Equals(
        Assembly.GetEntryAssembly()?.GetName().Name,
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
