string? text = Environment.GetEnvironmentVariable("PORT");
int port = int.TryParse(text, out int parsed) && parsed is >= 1 and <= 65535 ? parsed : 8080;
Console.WriteLine($"PORT = {text ?? "(не задано)"} → використовую {port}");
