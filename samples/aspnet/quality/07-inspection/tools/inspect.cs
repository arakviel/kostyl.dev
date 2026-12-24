// Інспекція рішення. Запуск із кореня: dotnet run tools/inspect.cs
// Код виходу 1, якщо InspectCode щось знайшов.
using System.Diagnostics;
using System.Text.Json;

const string report = "artifacts/inspect.sarif";

var inspect = Process.Start(
    "dotnet",
    ["jb", "inspectcode", "TaskManager.slnx", $"--output={report}", "--verbosity=WARN"]
);
await inspect.WaitForExitAsync();

if (inspect.ExitCode != 0)
{
    return inspect.ExitCode;
}

using var sarif = JsonDocument.Parse(await File.ReadAllTextAsync(report));
var results = sarif.RootElement.GetProperty("runs")[0].GetProperty("results");

foreach (var result in results.EnumerateArray())
{
    var location = result.GetProperty("locations")[0].GetProperty("physicalLocation");
    var file = location.GetProperty("artifactLocation").GetProperty("uri").GetString();
    var line = location.GetProperty("region").GetProperty("startLine").GetInt32();
    var message = result.GetProperty("message").GetProperty("text").GetString();
    Console.WriteLine($"{file}({line}): {result.GetProperty("ruleId").GetString()}: {message}");
}

Console.WriteLine($"InspectCode: {results.GetArrayLength()}");
return results.GetArrayLength() == 0 ? 0 : 1;
