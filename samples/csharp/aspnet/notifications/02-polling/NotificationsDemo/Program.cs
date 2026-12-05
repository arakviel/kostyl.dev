using Microsoft.EntityFrameworkCore;
using NotificationsDemo.Endpoints;
using NotificationsDemo.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=notifications.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapNotificationEndpoints();

app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
