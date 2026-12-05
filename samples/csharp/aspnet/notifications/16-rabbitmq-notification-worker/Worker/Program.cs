using Messaging;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<RabbitConnection>();
builder.Services.AddSingleton<RabbitPublisher>();
builder.Services.AddHostedService<EmailConsumer>();

builder.Build().Run();
