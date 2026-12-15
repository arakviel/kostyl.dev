// Генерує public/queue-viz/*.json: dotnet run --project tools/queue-viz
using System.Diagnostics;
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using QueueViz;

// сцена з пулом потоків потребує рівно двох робочих потоків: перезапускаємося з такою кількістю «процесорів»
if (Environment.ProcessorCount != 2)
{
    var start = new ProcessStartInfo(Environment.ProcessPath!);
    start.Environment["DOTNET_PROCESSOR_COUNT"] = "2";

    if (Path.GetFileNameWithoutExtension(start.FileName) == "dotnet")
    {
        start.ArgumentList.Add(typeof(Program).Assembly.Location);
    }

    using Process child = Process.Start(start)!;
    child.WaitForExit();
    return child.ExitCode;
}

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DirectoryInfo? root = new(Directory.GetCurrentDirectory());

while (root is not null && !File.Exists(Path.Combine(root.FullName, "nuxt.config.ts")))
{
    root = root.Parent;
}

if (root is null)
{
    Console.Error.WriteLine("Запускайте з репозиторію сайту: не знайдено nuxt.config.ts");
    return 1;
}

string target = Path.Combine(root.FullName, "public", "queue-viz");
Directory.CreateDirectory(target);

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

(string Id, string Title, Func<Scene>[] Scenes)[] sets =
[
    ("channel-backpressure", "Обмежений канал: виробник чекає", [Channels.Wait]),
    ("channel-drop", "Повний канал: що відкидається", [Channels.DropOldest, Channels.DropNewest, Channels.DropWrite]),
    ("pool-queues", "Черги пулу потоків і крадіжка задач", [Pool.Stealing]),
];

int total = 0;

foreach (var (id, title, builders) in sets)
{
    List<Scene> scenes = builders.Select(build => build()).ToList();
    total += scenes.Count;
    string json = JsonSerializer.Serialize(new { format = 1, set = id, title, pace = 1700, scenes }, options);
    File.WriteAllText(Path.Combine(target, $"{id}.json"), json);
    Console.WriteLine($"{id,-22} {json.Length / 1024,3} КБ  {string.Join(", ", scenes.Select(s => $"{s.Name} ({s.Steps.Count})"))}");
}

Console.WriteLine($"Сцен: {total}, наборів: {sets.Length}. Кожен стан звірено зі справжнім каналом і пулом потоків.");
return 0;
