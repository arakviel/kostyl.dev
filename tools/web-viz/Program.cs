// Генерує public/web-viz/*.json: dotnet run --project tools/web-viz
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebViz;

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

string target = Path.Combine(root.FullName, "public", "web-viz");
Directory.CreateDirectory(target);

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

(string Id, string Title, Func<Task<Scene>>[] Scenes)[] sets =
[
    ("middleware-flow", "Запит проходить конвеєр", [Pipeline.ThereAndBack, Pipeline.ShortCircuit]),
    ("middleware-errors", "Обробник помилок стоїть першим", [Pipeline.Errors]),
    ("di-lifetimes", "Часи життя сервісів", [() => Task.FromResult(Lifetimes.Three())]),
    ("di-captive", "Scoped у полоні singleton", [() => Task.FromResult(Lifetimes.Captive())]),
];

int total = 0;

foreach (var (id, title, builders) in sets)
{
    var scenes = new List<Scene>();

    foreach (var build in builders)
    {
        scenes.Add(await build());
    }

    total += scenes.Count;
    string json = JsonSerializer.Serialize(new { format = 1, set = id, title, pace = 1700, scenes }, options);
    File.WriteAllText(Path.Combine(target, $"{id}.json"), json);
    Console.WriteLine($"{id,-18} {json.Length / 1024,3} КБ  {string.Join(", ", scenes.Select(s => $"{s.Name} ({s.Steps.Count})"))}");
}

Console.WriteLine($"Сцен: {total}, наборів: {sets.Length}. Усе записано зі справжнього сервера та DI-контейнера.");
return 0;
