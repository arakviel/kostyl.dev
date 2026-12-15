// Генерує public/threads-viz/*.json: dotnet run --project tools/threads-viz
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ThreadsViz;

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

string target = Path.Combine(root.FullName, "public", "threads-viz");
Directory.CreateDirectory(target);

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

(string Id, string Title, Func<Scene>[] Scenes)[] sets =
[
    ("race-counter", "Два потоки і один лічильник", [Race.LostUpdate, Race.WithLock]),
    ("deadlock", "Взаємне блокування", [Race.Deadlock, Race.Ordered]),
    ("async-await", "Що відбувається під час await", [Async.TwoAwaits]),
];

int total = 0;

foreach (var (id, title, builders) in sets)
{
    List<Scene> scenes = builders.Select(build => build()).ToList();
    total += scenes.Count;
    string json = JsonSerializer.Serialize(new { format = 1, set = id, title, pace = 1700, scenes }, options);
    File.WriteAllText(Path.Combine(target, $"{id}.json"), json);
    Console.WriteLine($"{id,-14} {json.Length / 1024,3} КБ  {string.Join(", ", scenes.Select(s => $"{s.Name} ({s.Steps.Count})"))}");
}

Console.WriteLine($"Сцен: {total}, наборів: {sets.Length}. Значення й блокування записані зі справжніх потоків.");
return 0;
