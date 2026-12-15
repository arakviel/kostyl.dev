// Генерує public/exc-viz/*.json: dotnet run --project tools/exc-viz
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExcViz;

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

string target = Path.Combine(root.FullName, "public", "exc-viz");
Directory.CreateDirectory(target);

var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

(string Id, string Title, Func<Scene> Scene)[] sets =
[
    ("exception-passes", "Два проходи: спочатку пошук, потім finally", Catalog.TwoPasses),
    ("exception-unwind", "Розмотування стека", Catalog.Unwind),
    ("exception-rethrow", "if і throw; проти when", Catalog.Rethrow),
];

foreach (var (id, title, build) in sets)
{
    Scene scene = build();
    string json = JsonSerializer.Serialize(new { format = 1, set = id, title, pace = 2100, scenes = new[] { scene } }, options);
    File.WriteAllText(Path.Combine(target, $"{id}.json"), json);
    Console.WriteLine($"{id,-18} {json.Length / 1024,3} КБ  {scene.Name} ({scene.Steps.Count})");
}

Console.WriteLine($"Наборів: {sets.Length}. Вивід кожної сцени збігся з виводом у лекції.");
return 0;
