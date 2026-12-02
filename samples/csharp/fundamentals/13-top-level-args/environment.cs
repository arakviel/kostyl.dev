// Поглиблений розділ: змінні оточення
string mode = Environment.GetEnvironmentVariable("APP_MODE") ?? "(не задано)";
Console.WriteLine($"APP_MODE = {mode}");

Environment.SetEnvironmentVariable("APP_MODE", "змінено в програмі");
Console.WriteLine($"після Set у процесі: {Environment.GetEnvironmentVariable("APP_MODE")}");
Console.WriteLine($"Is64BitProcess: {Environment.Is64BitProcess}, ProcessorCount > 0: {Environment.ProcessorCount > 0}");
