using WebChat.Hubs;
using WebChat.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PresenceTracker>();
builder.Services.AddSignalR();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<ChatHub>("/hub/chat");

app.Run();
