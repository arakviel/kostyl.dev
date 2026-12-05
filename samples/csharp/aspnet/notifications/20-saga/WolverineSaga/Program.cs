using JasperFx.Resources;
using Microsoft.EntityFrameworkCore;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;
using WolverineSaga;

var builder = WebApplication.CreateBuilder(args);

var database = builder.Configuration.GetConnectionString("Db")
    ?? "Host=localhost;Port=5432;Database=saga_wolverine;Username=postgres;Password=dev-only-password";

builder.Host.UseWolverine(opts =>
{
    opts.PersistMessagesWithPostgresql(database, "wolverine");
    opts.Services.AddDbContextWithWolverineIntegration<AppDbContext>(o => o.UseNpgsql(database));
    opts.UseEntityFrameworkCoreTransactions();
    opts.Policies.AutoApplyTransactions();

    // Без broker: повідомлення йдуть локальними чергами, які зберігаються в базі
    opts.Policies.UseDurableLocalQueues();
});

builder.Host.UseResourceSetupOnStartup();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();

app.MapPost("/purchases/{course}", async (string course, IMessageBus bus) =>
{
    var id = Guid.CreateVersion7();
    await bus.PublishAsync(new StartPurchase(id, course));
    return Results.Accepted($"/purchases/{id}", new { id });
});

app.MapGet("/purchases/{id:guid}", async (Guid id, AppDbContext db) =>
    await db.Purchases.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id) is { } p
        ? Results.Ok(new { p.Id, p.Course, p.State })
        : Results.NotFound());

app.Run();
