var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
builder.Services.AddSingleton<World>();
builder.Services.AddSingleton<Callbacks>();

var app = builder.Build();

app.MapGet("/", (World world) => Results.Content(Pages.Chat(world), "text/html; charset=utf-8"));
app.MapGet("/business", (World world) => Results.Content(Pages.Business(world), "text/html; charset=utf-8"));
app.MapDelete("/", (World world) => world.Clear());   // чистий стан між прогонами

app.MapBot();
app.MapAggregators(app.Configuration["AppUrl"]!);

app.Run();
