using WebChat.Endpoints;
using WebChat.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ConnectionManager>();

var app = builder.Build();

app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(30)
});

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapChatEndpoints();

app.Run();
