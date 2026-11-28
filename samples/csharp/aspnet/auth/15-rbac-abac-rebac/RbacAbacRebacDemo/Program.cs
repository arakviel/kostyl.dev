using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using RbacAbacRebacDemo;
using RbacAbacRebacDemo.Auth;
using RbacAbacRebacDemo.Security;

var builder = WebApplication.CreateBuilder(args);

var dbPath = builder.Configuration["DatabasePath"] ?? "rbac-abac-rebac-demo.db";
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}"));

builder.Services
    .AddAuthentication(DemoUserAuthHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, DemoUserAuthHandler>(
        DemoUserAuthHandler.SchemeName, _ => { });

// RBAC + Permission-RBAC + ABAC + ReBAC
builder.Services.AddSingleton<PermissionService>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddScoped<IAuthorizationHandler, DocumentAuthorizationHandler>();
builder.Services.AddScoped<RebacService>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("admin"));
    options.AddPolicy("CanEditCatalog", p => p.RequireRole("admin", "editor"));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    AppDbContext.Seed(db);
}

app.UseAuthentication();
app.UseAuthorization();

// --- RBAC (за ролями та динамічними дозволами) ---

app.MapGet("/api/rbac/documents", async (AppDbContext db) =>
    Results.Ok(await db.Documents.AsNoTracking().Select(d => new
    {
        d.Id, d.Title, d.OwnerId, d.Status, d.Department, d.Sensitivity
    }).ToListAsync()))
    .RequireAuthorization();

app.MapPost("/api/rbac/documents", () =>
    Results.Ok(new { message = "Роль дозволяє створювати документи." }))
    .RequireAuthorization("CanEditCatalog");

app.MapDelete("/api/rbac/documents/{id:int}", (int id) =>
    Results.Ok(new { message = $"Документ #{id} видалено (перевірка Permission:DocumentDelete)." }))
    .RequireAuthorization("Permission:DocumentDelete");

// --- ABAC (Resource-based Authorization через IAuthorizationService) ---

app.MapGet("/api/abac/documents/{id:int}", async (
    int id, HttpContext ctx, AppDbContext db, IAuthorizationService authService) =>
{
    var doc = await db.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
    if (doc is null) return Results.NotFound();

    var result = await authService.AuthorizeAsync(ctx.User, doc, DocumentOperations.Read);
    if (!result.Succeeded)
        return ForbiddenWithReasons(result);

    return Results.Ok(doc);
}).RequireAuthorization();

app.MapPut("/api/abac/documents/{id:int}", async (
    int id, UpdateDocumentRequest req, HttpContext ctx, AppDbContext db, IAuthorizationService authService) =>
{
    var doc = await db.Documents.FindAsync(id);
    if (doc is null) return Results.NotFound();

    var result = await authService.AuthorizeAsync(ctx.User, doc, DocumentOperations.Edit);
    if (!result.Succeeded)
        return ForbiddenWithReasons(result);

    doc.Title = req.Title;
    doc.Content = req.Content;
    await db.SaveChangesAsync();
    return Results.Ok(doc);
}).RequireAuthorization();

app.MapPost("/api/abac/documents/{id:int}/publish", async (
    int id, HttpContext ctx, AppDbContext db, IAuthorizationService authService) =>
{
    var doc = await db.Documents.FindAsync(id);
    if (doc is null) return Results.NotFound();

    var result = await authService.AuthorizeAsync(ctx.User, doc, DocumentOperations.Publish);
    if (!result.Succeeded)
        return ForbiddenWithReasons(result);

    doc.Status = "published";
    await db.SaveChangesAsync();
    return Results.Ok(new { doc.Id, doc.Title, doc.Status });
}).RequireAuthorization();

// --- ReBAC (граф відносин у SQLite) ---

app.MapGet("/api/rebac/documents/{id:int}", async (
    int id, HttpContext ctx, AppDbContext db, RebacService rebac) =>
{
    var doc = await db.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
    if (doc is null) return Results.NotFound();

    var userId = ctx.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
    var canView = await rebac.CheckAsync(userId, "document", id.ToString(), "viewer");

    return canView
        ? Results.Ok(doc)
        : Results.Json(new { error = "Немає відношення доступу до документа." }, statusCode: 403);
}).RequireAuthorization();

app.MapPost("/api/rebac/documents/{id:int}/share", async (
    int id, ShareDocumentRequest req, HttpContext ctx, AppDbContext db, RebacService rebac) =>
{
    var userId = ctx.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
    var isOwner = await rebac.CheckAsync(userId, "document", id.ToString(), "owner");
    if (!isOwner)
        return Results.Json(new { error = "Надавати доступ може лише власник (owner)." }, statusCode: 403);

    var tuple = new AuthorizationTuple
    {
        ResourceType = "document",
        ResourceId = id.ToString(),
        Relation = req.Relation,
        SubjectType = req.SubjectType,
        SubjectId = req.SubjectId,
        SubjectRelation = req.SubjectRelation
    };

    db.AuthorizationTuples.Add(tuple);
    await db.SaveChangesAsync();

    return Results.Created($"/api/rebac/documents/{id}/permissions", tuple);
}).RequireAuthorization();

app.MapGet("/api/rebac/documents/{id:int}/permissions", async (int id, AppDbContext db) =>
{
    var tuples = await db.AuthorizationTuples
        .AsNoTracking()
        .Where(t => t.ResourceType == "document" && t.ResourceId == id.ToString())
        .ToListAsync();

    return Results.Ok(tuples);
}).RequireAuthorization();

app.Run();

static IResult ForbiddenWithReasons(AuthorizationResult result)
{
    var reasons = result.Failure?.FailureReasons.Select(r => r.Message).ToArray() ?? [];
    return Results.Json(new { error = "Access denied.", reasons }, statusCode: 403);
}

public partial class Program;
